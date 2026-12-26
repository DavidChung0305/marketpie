param(
    [switch]$Apply,
    [switch]$Reset,
    [string]$ProjectRoot = (Split-Path (Split-Path $PSScriptRoot))
)
$ErrorActionPreference = 'Stop'
Set-Location -LiteralPath $ProjectRoot
$taskDir = $PSScriptRoot
$today = (Get-Date).ToString('yyyy-MM-dd')
& node (Join-Path $taskDir 'build-demo.mjs') $today
if ($LASTEXITCODE -ne 0) { throw 'Demo plan generation failed.' }
$plan = Get-Content -LiteralPath (Join-Path $taskDir ('plan-' + $today + '.json')) -Raw -Encoding UTF8 | ConvertFrom-Json
$manifest = Get-Content -LiteralPath (Join-Path $taskDir 'manifest.json') -Raw -Encoding UTF8 | ConvertFrom-Json
$protected = @('Categories', 'DocumentTypes', 'Permissions', 'RolePermissions', 'Roles')
$names = @($plan.Tables.PSObject.Properties.Name)
if (@($names | Where-Object { $_ -in $protected -or $_ -eq 'Accounts' }).Count -gt 0) { throw 'Protected table appeared in replace plan.' }
if (-not $Apply) { Write-Output 'Preview only. Use -Apply to replace the authorized demo data; use -Apply -Reset for later rehearsals.'; exit 0 }
if ($plan.AsOf -ne $today -or $today -gt '2026-11-04') { throw 'Plan date must be today and within the presentation window.' }
if (-not $manifest.BackupVerified) { throw 'Verified original backup is required.' }

Add-Type -AssemblyName System.Data
$config = Get-Content -LiteralPath (Join-Path $ProjectRoot 'prjMarketPie\appsettings.json') -Raw -Encoding UTF8 | ConvertFrom-Json
$connectionValue = $config.ConnectionStrings.MarketPieDB
if ($env:ConnectionStrings__MarketPieDB) { $connectionValue = $env:ConnectionStrings__MarketPieDB }
$db = New-Object System.Data.SqlClient.SqlConnection($connectionValue)
$db.Open()
$tx = $null
function New-DbCommand([string]$sql) {
    $c = $db.CreateCommand(); $c.CommandText = $sql; $c.CommandTimeout = 60
    if ($null -ne $script:tx) { $c.Transaction = $script:tx }
    return $c
}
function Scalar([string]$sql) { $c = New-DbCommand $sql; try { return $c.ExecuteScalar() } finally { $c.Dispose() } }
function Execute([string]$sql) { $c = New-DbCommand $sql; try { [void]$c.ExecuteNonQuery() } finally { $c.Dispose() } }
function Hash([string]$value) {
    $h = [Security.Cryptography.SHA256]::Create()
    try { return ([BitConverter]::ToString($h.ComputeHash([Text.Encoding]::UTF8.GetBytes($value)))).Replace('-', '') } finally { $h.Dispose() }
}
function Table-Json([string]$name) {
    $spec = @($manifest.Tables | Where-Object name -eq $name)[0]
    if ($null -eq $spec -or $name -notmatch '^[A-Za-z]+$') { throw ('Unknown table: ' + $name) }
    return [string](Scalar ('SELECT (SELECT * FROM dbo.[' + $name + '] ORDER BY ' + $spec.pk + ' FOR JSON PATH,INCLUDE_NULL_VALUES)'))
}
function Schema-Hash {
    $parts = @($manifest.SchemaQueries | ForEach-Object { [string](Scalar ('SELECT (' + $_ + ' FOR JSON PATH,INCLUDE_NULL_VALUES)')) })
    return Hash ($parts -join [Environment]::NewLine)
}
function Verify-Protected {
    foreach ($name in $protected) {
        if ((Hash (Table-Json $name)) -ne $manifest.TableHashes.$name) { throw ('Protected table has changed: ' + $name) }
    }
    if ((Schema-Hash) -ne $manifest.SchemaHash) { throw 'Database schema differs from the inspected baseline.' }
}
function Verify-MarketNumbers {
    $sequence = Read-Table "SELECT CAST(current_value AS bigint) AS CurrentValue,CAST(increment AS bigint) AS Step,CAST(minimum_value AS bigint) AS Minimum,CAST(maximum_value AS bigint) AS Maximum,is_cycling FROM sys.sequences WHERE object_id=OBJECT_ID('dbo.SeqMarketNo')"
    if ($sequence.Rows.Count -ne 1) { throw 'SeqMarketNo is missing.' }
    $s = $sequence.Rows[0]
    if ($s.Step -ne 1 -or $s.Minimum -ne 1 -or $s.Maximum -ne 99999999 -or $s.is_cycling) { throw 'Unexpected SeqMarketNo definition.' }
    $numbers = @($plan.Tables.Markets | ForEach-Object { $_.MarketNo })
    if (@($numbers | Sort-Object -Unique).Count -ne $numbers.Count) { throw 'Duplicate MarketNo in demo plan.' }
    foreach ($market in $plan.Tables.Markets) {
        if ($market.MarketNo -cnotmatch '^MKT[0-9]{8}$' -or [long]$market.MarketNo.Substring(3) -lt 1) { throw 'Invalid MarketNo in demo plan.' }
        if ([long]$market.MarketNo.Substring(3) -gt [long]$s.CurrentValue) { throw 'Reserved MarketNo is ahead of SeqMarketNo. Do not reset or rewind the sequence.' }
        $command = New-DbCommand 'SELECT COUNT(*) FROM dbo.Markets WHERE (MarketNo=@number AND MarketID<>@id) OR (MarketID=@id AND MarketNo<>@number)'
        [void]$command.Parameters.AddWithValue('@number', [string]$market.MarketNo)
        [void]$command.Parameters.AddWithValue('@id', [int]$market.MarketID)
        try { if ([int]$command.ExecuteScalar() -ne 0) { throw ('MarketNo conflicts with current data: ' + $market.MarketID) } } finally { $command.Dispose() }
    }
    $sequence.Dispose()
}
function Read-Table([string]$sql) {
    $command = New-DbCommand $sql
    $table = New-Object System.Data.DataTable
    try { $reader = $command.ExecuteReader(); $table.Load($reader); $reader.Close() } finally { $command.Dispose() }
    return ,$table
}
try {
    if ([string](Scalar 'SELECT DB_NAME()') -ne 'marketpiedb') { throw 'Unexpected database.' }
    Verify-Protected
    if ([int](Scalar 'SELECT COUNT(*) FROM sys.triggers WHERE parent_class=1 AND is_disabled=0') -ne 0) { throw 'Unreviewed table triggers are present.' }
    $backupDir = [string](Scalar "SELECT SERVERPROPERTY('InstanceDefaultBackupPath')")
    $backupPath = Join-Path $backupDir ('marketpiedb_before_demo_apply_' + (Get-Date -Format 'yyyyMMdd_HHmmss') + '.bak')
    $backup = New-DbCommand 'BACKUP DATABASE [marketpiedb] TO DISK=@path WITH COPY_ONLY,CHECKSUM'
    $backup.CommandTimeout = 120
    [void]$backup.Parameters.AddWithValue('@path', $backupPath)
    [void]$backup.ExecuteNonQuery()
    $backup.CommandText = 'RESTORE VERIFYONLY FROM DISK=@path WITH CHECKSUM'
    [void]$backup.ExecuteNonQuery(); $backup.Dispose()

    $tx = $db.BeginTransaction([System.Data.IsolationLevel]::Serializable)
    Execute 'SET XACT_ABORT ON; SET LOCK_TIMEOUT 10000;'
    foreach ($name in @($manifest.Tables.name | Sort-Object)) {
        [void](Scalar ('SELECT COUNT_BIG(*) FROM dbo.[' + $name + '] WITH (TABLOCKX,HOLDLOCK)'))
    }
    Verify-Protected
    Verify-MarketNumbers
    if (-not $Reset) {
        foreach ($name in $names | Where-Object { $_ -notin @('LogInLogs', 'Notifications') }) {
            if ((Hash (Table-Json $name)) -ne $manifest.TableHashes.$name) { throw ('Data changed since inspection; recheck before applying: ' + $name) }
        }
    }
    $keepIDs = (@($plan.AccountStates | ForEach-Object { [int]$_.AccountID }) -join ',')
    $authSql = 'SELECT (SELECT AccountID,AccountEmail,Password,MustChangePassword,PasswordResetTokenHash,PasswordResetExpiresAt,PasswordResetUsedAt FROM Accounts WHERE AccountID IN (' + $keepIDs + ') ORDER BY AccountID FOR JSON PATH,INCLUDE_NULL_VALUES)'
    $authBefore = Hash ([string](Scalar $authSql))
    if ([int](Scalar ('SELECT COUNT(*) FROM Accounts WHERE AccountID IN (' + $keepIDs + ')')) -ne @($plan.AccountStates).Count) { throw 'A retained login account is missing.' }
    $knownAccountIDs = @((Get-Content (Join-Path $taskDir 'before.normalized.json') -Raw -Encoding UTF8 | ConvertFrom-Json).Accounts | ForEach-Object { [int]$_.AccountID }) -join ','
    if (-not $Reset -and [int](Scalar ('SELECT COUNT(*) FROM Accounts WHERE AccountID NOT IN (' + $knownAccountIDs + ')')) -gt 0) { throw 'New accounts appeared after the backup; incorporate them before proceeding.' }

    # Explicitly delete children before their parents. No DDL or identity reseeding.
    $deleteOrder = @('Notifications','VendorMarketAbsences','MemberMarketFavorites','MemberBrandFollows','VendorMarketFavorites','VendorOrganizerFollows','AccountSuspensions','LogInLogs','SupportTickets','SystemAnnouncements','VendorAnnouncements','VendorEvents','OrganizerRecords','VendorRecords','MarketBooths','VendorApplications','MarketAnnouncements','MarketChangeRequests','MarketPromotions','ListingCreditUsages','ListingPlanPurchases','Payments','MarketCategories','MarketImages','MarketSchedules','Markets','VendorDocuments','VendorImages','VendorProducts','VendorCategories','CategoryRequiredDocuments','Vendors','Organizers','Members','Staffs','ListingPlans','PromotionPlans')
    if (@(Compare-Object ($names | Sort-Object) ($deleteOrder | Sort-Object)).Count -ne 0) { throw 'Replace table allowlist mismatch.' }
    foreach ($name in $deleteOrder) { Execute ('DELETE FROM dbo.[' + $name + ']') }
    Execute ('DELETE FROM dbo.Accounts WHERE AccountID NOT IN (' + $keepIDs + ')')
    foreach ($account in $plan.AccountStates) {
        $command = New-DbCommand 'UPDATE dbo.Accounts SET Status=@status WHERE AccountID=@id'
        [void]$command.Parameters.AddWithValue('@status', [int]$account.Status)
        [void]$command.Parameters.AddWithValue('@id', [int]$account.AccountID)
        [void]$command.ExecuteNonQuery(); $command.Dispose()
    }
    $insertOrder = @($deleteOrder); [array]::Reverse($insertOrder)
    foreach ($name in $insertOrder) {
        $rows = @($plan.Tables.$name)
        if ($rows.Count -eq 0) { continue }
        $table = Read-Table ('SELECT TOP (0) * FROM dbo.[' + $name + ']')
        foreach ($column in $table.Columns) { $column.ReadOnly = $false; $column.AutoIncrement = $false }
        foreach ($source in $rows) {
            $row = $table.NewRow()
            foreach ($column in $table.Columns) {
                $property = $source.PSObject.Properties[$column.ColumnName]
                if ($null -eq $property) { throw ('Missing field in plan: ' + $name + '.' + $column.ColumnName) }
                $value = $property.Value
                if ($null -eq $value) { $row[$column.ColumnName] = [DBNull]::Value }
                elseif ($column.DataType -eq [TimeSpan]) { $row[$column.ColumnName] = [TimeSpan]::Parse([string]$value, [Globalization.CultureInfo]::InvariantCulture) }
                elseif ($column.DataType -eq [DateTime]) { $row[$column.ColumnName] = [DateTime]::Parse([string]$value, [Globalization.CultureInfo]::InvariantCulture, [Globalization.DateTimeStyles]::RoundtripKind) }
                else { $row[$column.ColumnName] = $value }
            }
            [void]$table.Rows.Add($row)
        }
        $options = [System.Data.SqlClient.SqlBulkCopyOptions]::KeepIdentity -bor [System.Data.SqlClient.SqlBulkCopyOptions]::KeepNulls -bor [System.Data.SqlClient.SqlBulkCopyOptions]::CheckConstraints
        $bulk = New-Object System.Data.SqlClient.SqlBulkCopy($db, $options, $tx)
        try {
            $bulk.DestinationTableName = 'dbo.[' + $name + ']'
            $bulk.BulkCopyTimeout = 60
            foreach ($column in $table.Columns) { [void]$bulk.ColumnMappings.Add($column.ColumnName, $column.ColumnName) }
            $bulk.WriteToServer($table)
        } finally { $bulk.Dispose(); $table.Dispose() }
    }
    $validation = Read-Table (Get-Content -LiteralPath (Join-Path $taskDir 'validate-demo.sql') -Raw -Encoding UTF8)
    $failed = @($validation.Rows | Where-Object { $_.Failures -gt 0 })
    if ($failed.Count -gt 0) {
        $failed | ForEach-Object { Write-Output ($_.CheckName + ': ' + $_.IDs) }
        throw 'Demo integrity validation failed; all data changes will be rolled back.'
    }
    foreach ($name in $names) {
        if ([int](Scalar ('SELECT COUNT(*) FROM dbo.[' + $name + ']')) -ne @($plan.Tables.$name).Count) { throw ('Unexpected row count: ' + $name) }
    }
    Verify-Protected
    if ((Hash ([string](Scalar $authSql))) -ne $authBefore) { throw 'Retained login credentials changed.' }
    $checkCount = $validation.Rows.Count
    $validation.Dispose()
    $tx.Commit(); $tx.Dispose(); $tx = $null
    # Validate once more after commit, using the actual committed database.
    Verify-Protected
    $afterValidation = Read-Table (Get-Content -LiteralPath (Join-Path $taskDir 'validate-demo.sql') -Raw -Encoding UTF8)
    $afterFailures = @($afterValidation.Rows | Where-Object { $_.Failures -gt 0 })
    $report = [ordered]@{ CompletedAt=(Get-Date).ToString('o'); AsOf=$today; BackupPath=$backupPath; OriginalBackup=$manifest.BackupPath; ProtectedTablesUnchanged=$true; SchemaUnchanged=$true; LoginCredentialsPreserved=$true; Checks=$checkCount; Failures=$afterFailures.Count; Accounts=@($plan.AccountStates).Count; RowCounts=$plan.Summary }
    $utf8 = New-Object Text.UTF8Encoding($false)
    [IO.File]::WriteAllText((Join-Path $taskDir 'result.json'), (ConvertTo-Json -InputObject $report -Depth 10), $utf8)
    $logins = Read-Table ('SELECT a.AccountID,a.AccountEmail,s.StaffName,o.OrganizerName,v.VendorName,m.NickName FROM Accounts a LEFT JOIN Staffs s ON s.AccountID=a.AccountID LEFT JOIN Organizers o ON o.AccountID=a.AccountID LEFT JOIN Vendors v ON v.AccountID=a.AccountID LEFT JOIN Members m ON m.AccountID=a.AccountID ORDER BY a.AccountID')
    $loginRows = @($logins.Rows | ForEach-Object { [pscustomobject]@{AccountID=$_.AccountID;Login=$_.AccountEmail;Name=(@($_.StaffName,$_.OrganizerName,$_.VendorName,$_.NickName) | Where-Object { $_ -isnot [DBNull] }) -join ''} })
    [IO.File]::WriteAllText((Join-Path $taskDir 'demo-logins.json'), (ConvertTo-Json -InputObject $loginRows -Depth 4), $utf8)
    ConvertTo-Json -InputObject $report -Depth 10 -Compress
    if ($afterFailures.Count -gt 0) { throw 'Post-commit validation found a concurrent change; see result.json.' }
} catch {
    if ($null -ne $tx) { try { $tx.Rollback() } catch {}; $tx.Dispose(); $tx = $null }
    throw
} finally { $db.Dispose() }
