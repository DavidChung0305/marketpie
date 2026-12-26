namespace prjMarketPie.Services
{
    // VendorCalendarService 修改行程、公告的結果，Controller 依 Kind 決定回應的狀態碼
    public class CalendarResult
    {
        public enum ResultKind
        {
            Success,  // 200 / 201 / 204
            NotFound, // 404
            Invalid,  // 400：欄位錯誤，Field 是欄位名稱（camelCase）
            Conflict  // 409：Code 是原因代碼
        }

        public ResultKind Kind { get; private set; }

        public string? Code { get; private set; }

        public string? Field { get; private set; }

        public string Message { get; private set; } = "";

        // 成功時回傳給前端的資料
        public object? Data { get; private set; }

        public static CalendarResult Success(object? data = null)
        {
            return new CalendarResult { Kind = ResultKind.Success, Data = data };
        }

        public static CalendarResult NotFound(string message)
        {
            return new CalendarResult { Kind = ResultKind.NotFound, Message = message };
        }

        public static CalendarResult Invalid(string field, string message)
        {
            return new CalendarResult { Kind = ResultKind.Invalid, Field = field, Message = message };
        }

        public static CalendarResult Conflict(string code, string message)
        {
            return new CalendarResult { Kind = ResultKind.Conflict, Code = code, Message = message };
        }
    }
}
