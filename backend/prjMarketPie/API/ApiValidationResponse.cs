using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace prjMarketPie.API
{
    // 前台 API 的 400 回應：ProblemDetails 格式，欄位名稱轉成 camelCase 對應前台的 JSON 欄位
    // 例如 "Products[0].Name" → "products[0].name"
    public static class ApiValidationResponse
    {
        public static BadRequestObjectResult Create(ModelStateDictionary modelState)
        {
            Dictionary<string, string[]> errors = modelState
                .Where(e => e.Value != null && e.Value.Errors.Count > 0)
                .ToDictionary(
                    e => ToCamelCase(e.Key),
                    e => e.Value!.Errors.Select(x => x.ErrorMessage).ToArray());

            ValidationProblemDetails problem = new ValidationProblemDetails(errors)
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "資料驗證失敗"
            };
            return new BadRequestObjectResult(problem);
        }

        private static string ToCamelCase(string key)
        {
            return string.Join(".", key.Split('.').Select(part =>
                part.Length == 0 ? part : char.ToLowerInvariant(part[0]) + part.Substring(1)));
        }
    }
}
