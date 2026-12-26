namespace prjMarketPie.Services
{
    // VendorApplicationService 新增、取消報名的結果，Controller 依 Kind 決定回應的狀態碼
    public class ApplyResult
    {
        public enum ResultKind
        {
            Success,  // 200 / 201 / 204
            NotFound, // 404
            Invalid,  // 400：欄位錯誤，Field 是欄位名稱（camelCase）
            Conflict  // 409：報名條件不符，Code 是原因代碼
        }

        public ResultKind Kind { get; private set; }

        public int ApplicationId { get; private set; }

        public string? Code { get; private set; }

        public string? Field { get; private set; }

        public string Message { get; private set; } = "";

        public static ApplyResult Success(int applicationId)
        {
            return new ApplyResult { Kind = ResultKind.Success, ApplicationId = applicationId };
        }

        public static ApplyResult NotFound(string message)
        {
            return new ApplyResult { Kind = ResultKind.NotFound, Message = message };
        }

        public static ApplyResult Invalid(string field, string message)
        {
            return new ApplyResult { Kind = ResultKind.Invalid, Field = field, Message = message };
        }

        public static ApplyResult Conflict(string code, string message)
        {
            return new ApplyResult { Kind = ResultKind.Conflict, Code = code, Message = message };
        }
    }
}
