param(
    [switch]$Apply,
    [string]$ProjectRoot = 'C:\Users\USER\source\repos\MarketPieCore'
)
$ErrorActionPreference = 'Stop'
Set-Location -LiteralPath $ProjectRoot
$taskDir = $PSScriptRoot
$manifest = Get-Content (Join-Path $taskDir 'manifest.json') -Raw -Encoding UTF8 | ConvertFrom-Json
$original = Get-Content (Join-Path $taskDir 'before.normalized.json') -Raw -Encoding UTF8 | ConvertFrom-Json
$protected = @('Categories','DocumentTypes','Permissions','RolePermissions','Roles')
$targetIDs = @(1038..1049)
$originalIDs = @(1038..1042)
Add-Type -AssemblyName System.Data
$config = Get-Content (Join-Path $ProjectRoot 'prjMarketPie\appsettings.json') -Raw -Encoding UTF8 | ConvertFrom-Json
$connectionValue = $config.ConnectionStrings.MarketPieDB
if ($env:ConnectionStrings__MarketPieDB) { $connectionValue = $env:ConnectionStrings__MarketPieDB }
$db = New-Object System.Data.SqlClient.SqlConnection($connectionValue)
$db.Open()
$tx = $null
function Command([string]$sql) {
    $c=$db.CreateCommand(); $c.CommandText=$sql; $c.CommandTimeout=60
    if ($null -ne $script:tx) { $c.Transaction=$script:tx }
    return $c
}
function Scalar([string]$sql) { $c=Command $sql; try { return $c.ExecuteScalar() } finally { $c.Dispose() } }
function Execute([string]$sql) { $c=Command $sql; try { [void]$c.ExecuteNonQuery() } finally { $c.Dispose() } }
function Read-Table([string]$sql) {
    $c=Command $sql; $t=New-Object System.Data.DataTable
    try { $r=$c.ExecuteReader(); $t.Load($r); $r.Close() } finally { $c.Dispose() }
    return ,$t
}
function Hash([string]$text) {
    $h=[Security.Cryptography.SHA256]::Create()
    try { return ([BitConverter]::ToString($h.ComputeHash([Text.Encoding]::UTF8.GetBytes($text)))).Replace('-','') } finally { $h.Dispose() }
}
function Table-Hash([string]$name) {
    $spec=@($manifest.Tables | Where-Object name -eq $name)[0]
    return Hash ([string](Scalar ('SELECT (SELECT * FROM dbo.['+$name+'] ORDER BY '+$spec.pk+' FOR JSON PATH,INCLUDE_NULL_VALUES)')))
}
function Schema-Hash {
    return Hash (@($manifest.SchemaQueries | ForEach-Object { [string](Scalar ('SELECT ('+$_+' FOR JSON PATH,INCLUDE_NULL_VALUES)')) }) -join [Environment]::NewLine)
}
$sequenceDefinition = "SELECT (SELECT name,user_type_id,start_value,increment,minimum_value,maximum_value,is_cycling,is_cached,cache_size FROM sys.sequences WHERE object_id=OBJECT_ID('dbo.SeqMarketNo') FOR JSON PATH,INCLUDE_NULL_VALUES)"
try {
    if ([string](Scalar 'SELECT DB_NAME()') -ne 'marketpiedb') { throw 'Unexpected database.' }
    $seq=Read-Table "SELECT CAST(current_value AS bigint) AS CurrentValue,CAST(increment AS bigint) AS Step,CAST(minimum_value AS bigint) AS Minimum,CAST(maximum_value AS bigint) AS Maximum,is_cycling FROM sys.sequences WHERE object_id=OBJECT_ID('dbo.SeqMarketNo')"
    if ($seq.Rows.Count -ne 1 -or $seq.Rows[0].Step -ne 1 -or $seq.Rows[0].Minimum -ne 1 -or $seq.Rows[0].Maximum -ne 99999999 -or $seq.Rows[0].is_cycling) { throw 'Unexpected SeqMarketNo definition.' }
    $sequenceBefore=[long]$seq.Rows[0].CurrentValue
    $seq.Dispose()
    $markets=Read-Table 'SELECT MarketID,MarketNo,MarketName FROM dbo.Markets WHERE MarketID BETWEEN 1038 AND 1049 ORDER BY MarketID'
    if ($markets.Rows.Count -ne 12) { throw 'Expected demo markets are missing.' }
    if (-not $Apply) {
        $markets.Rows | ForEach-Object { [pscustomobject]@{MarketID=$_.MarketID;MarketNo=$_.MarketNo;MarketName=$_.MarketName} } | ConvertTo-Json -Compress
        Write-Output 'Read-only preview. Use -Apply to repair MarketNo only.'
        exit 0
    }
    if ((Schema-Hash) -ne $manifest.SchemaHash) { throw 'Database schema changed since the baseline.' }
    foreach ($name in $protected) { if ((Table-Hash $name) -ne $manifest.TableHashes.$name) { throw ('Protected table changed: '+$name) } }
    if ([int](Scalar 'SELECT COUNT(*) FROM sys.triggers WHERE parent_class=1 AND is_disabled=0') -ne 0) { throw 'Unreviewed table triggers are present.' }
    $backupPath=Join-Path ([string](Scalar "SELECT SERVERPROPERTY('InstanceDefaultBackupPath')")) ('marketpiedb_before_marketno_fix_'+(Get-Date -Format 'yyyyMMdd_HHmmss')+'.bak')
    $backup=Command 'BACKUP DATABASE [marketpiedb] TO DISK=@path WITH COPY_ONLY,CHECKSUM'
    $backup.CommandTimeout=120; [void]$backup.Parameters.AddWithValue('@path',$backupPath)
    [void]$backup.ExecuteNonQuery(); $backup.CommandText='RESTORE VERIFYONLY FROM DISK=@path WITH CHECKSUM'
    [void]$backup.ExecuteNonQuery(); $backup.Dispose()

    $tx=$db.BeginTransaction([System.Data.IsolationLevel]::Serializable)
    Execute 'SET XACT_ABORT ON; SET LOCK_TIMEOUT 10000;'
    foreach ($name in @($manifest.Tables.name | Sort-Object)) { [void](Scalar ('SELECT COUNT_BIG(*) FROM dbo.['+$name+'] WITH (TABLOCKX,HOLDLOCK)')) }
    $beforeHashes=@{}
    foreach ($name in $manifest.Tables.name) { $beforeHashes[$name]=Table-Hash $name }
    foreach ($name in $protected) { if ($beforeHashes[$name] -ne $manifest.TableHashes.$name) { throw ('Protected table changed: '+$name) } }
    $schemaBefore=Schema-Hash
    $sequenceDefinitionBefore=Hash ([string](Scalar $sequenceDefinition))
    $marketColumns=[string](Scalar "SELECT STRING_AGG(CAST(QUOTENAME(name) AS nvarchar(max)),',') WITHIN GROUP(ORDER BY column_id) FROM sys.columns WHERE object_id=OBJECT_ID('dbo.Markets') AND name<>'MarketNo'")
    $marketRestSql='SELECT (SELECT '+$marketColumns+' FROM dbo.Markets ORDER BY MarketID FOR JSON PATH,INCLUDE_NULL_VALUES)'
    $otherMarketFieldsBefore=Hash ([string](Scalar $marketRestSql))
    $validationSql=Get-Content (Join-Path $taskDir 'validate-demo.sql') -Raw -Encoding UTF8
    $beforeValidation=Read-Table $validationSql
    $markets=Read-Table 'SELECT MarketID,MarketNo,MarketName FROM dbo.Markets WHERE MarketID BETWEEN 1038 AND 1049 ORDER BY MarketID'
    if ($markets.Rows.Count -ne 12) { throw 'Demo market list changed.' }
    $numbers=[ordered]@{}
    $issued=New-Object 'System.Collections.Generic.List[object]'
    $changes=New-Object 'System.Collections.Generic.List[object]'
    # Check every restored number before consuming any new sequence values.
    foreach ($id in $originalIDs) {
        $source=@($original.Markets | Where-Object MarketID -eq $id)[0]
        if ($source.MarketNo -cnotmatch '^MKT[0-9]{8}$') { throw 'Invalid original number in backup.' }
        $c=Command 'SELECT COUNT(*) FROM dbo.Markets WHERE MarketNo=@number AND MarketID<>@id'
        [void]$c.Parameters.AddWithValue('@number',[string]$source.MarketNo); [void]$c.Parameters.AddWithValue('@id',[int]$id)
        try { if ([int]$c.ExecuteScalar() -gt 0) { throw ('Original number is already used: '+$source.MarketNo) } } finally { $c.Dispose() }
        $numbers[[string]$id]=[string]$source.MarketNo
    }
    foreach ($market in $markets.Rows) {
        $id=[int]$market.MarketID
        if ($id -notin $originalIDs) {
            if ($market.MarketNo -cmatch '^MKT[0-9]{8}$' -and [long]$market.MarketNo.Substring(3) -ge 1) {
                $numbers[[string]$id]=[string]$market.MarketNo
            } else {
                $serial=[long](Scalar 'SELECT NEXT VALUE FOR dbo.SeqMarketNo AS Value')
                if ($serial -lt 1 -or $serial -gt 99999999) { throw 'SeqMarketNo is out of range.' }
                $number='MKT'+$serial.ToString('D8')
                $numbers[[string]$id]=$number
                $issued.Add([pscustomobject]@{MarketID=$id;MarketNo=$number;Serial=$serial})
            }
        }
        $target=[string]$numbers[[string]$id]
        if ($market.MarketNo -cne $target) {
            $c=Command 'UPDATE dbo.Markets SET MarketNo=@number WHERE MarketID=@id AND MarketNo=@previous'
            [void]$c.Parameters.AddWithValue('@number',$target)
            [void]$c.Parameters.AddWithValue('@id',$id)
            [void]$c.Parameters.AddWithValue('@previous',[string]$market.MarketNo)
            try { if ($c.ExecuteNonQuery() -ne 1) { throw ('Concurrent change on market '+$id) } } finally { $c.Dispose() }
            $changes.Add([pscustomobject]@{MarketID=$id;Previous=[string]$market.MarketNo;MarketNo=$target})
        }
    }
    foreach ($name in $manifest.Tables.name | Where-Object { $_ -ne 'Markets' }) {
        if ((Table-Hash $name) -ne $beforeHashes[$name]) { throw ('Unrelated table changed: '+$name) }
    }
    if ((Hash ([string](Scalar $marketRestSql))) -ne $otherMarketFieldsBefore) { throw 'A market field other than MarketNo changed.' }
    if ((Schema-Hash) -ne $schemaBefore -or $schemaBefore -ne $manifest.SchemaHash) { throw 'Database schema changed.' }
    if ((Hash ([string](Scalar $sequenceDefinition))) -ne $sequenceDefinitionBefore) { throw 'Sequence definition changed.' }
    $validation=Read-Table $validationSql
    foreach ($row in $validation.Rows) {
        if ($row.CheckName -like 'market_number_*' -and $row.Failures -gt 0) { throw ($row.CheckName+': '+$row.IDs) }
        $old=@($beforeValidation.Rows | Where-Object CheckName -eq $row.CheckName)[0]
        if ($row.CheckName -notlike 'market_number_*' -and $row.Failures -gt $old.Failures) { throw ('New unrelated validation failure: '+$row.CheckName) }
    }
    $sequenceAfter=[long](Scalar "SELECT CAST(current_value AS bigint) FROM sys.sequences WHERE object_id=OBJECT_ID('dbo.SeqMarketNo')")
    $mapping=[ordered]@{Database='marketpiedb';AllocatedAt=(Get-Date).ToString('o');Sequence='dbo.SeqMarketNo';Numbers=$numbers;OriginalMarketIDs=$originalIDs;IssuedThisRun=@($issued.ToArray())}
    $utf8=New-Object Text.UTF8Encoding($false)
    $pending=Join-Path $taskDir 'market-numbers.pending.json'
    $mappingJson=ConvertTo-Json -InputObject $mapping -Depth 8
    [IO.File]::WriteAllText($pending,$mappingJson,$utf8)
    $report=[ordered]@{CompletedAt=(Get-Date).ToString('o');BackupPath=$backupPath;ChangedMarkets=$changes.Count;AllocatedNewNumbers=$issued.Count;SequenceBefore=$sequenceBefore;SequenceAfter=$sequenceAfter;OnlyMarketNoChanged=$true;OtherTablesUnchanged=$true;ProtectedTablesUnchanged=$true;SchemaUnchanged=$true;SequenceDefinitionUnchanged=$true;ValidationChecks=$validation.Rows.Count;ValidationFailures=@($validation.Rows | Where-Object Failures -gt 0).Count;Changes=@($changes.ToArray())}
    $tx.Commit(); $tx.Dispose(); $tx=$null
    [IO.File]::WriteAllText((Join-Path $taskDir 'market-numbers.json'),$mappingJson,$utf8)
    [IO.File]::WriteAllText((Join-Path $taskDir 'market-number-repair-result.json'),(ConvertTo-Json -InputObject $report -Depth 8),$utf8)
    ConvertTo-Json -InputObject $report -Depth 8 -Compress
} catch {
    if ($null -ne $tx) { try { $tx.Rollback() } catch {}; $tx.Dispose(); $tx=$null }
    throw
} finally { $db.Dispose() }
