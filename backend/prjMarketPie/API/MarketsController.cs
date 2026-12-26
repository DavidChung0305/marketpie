using Microsoft.AspNetCore.Mvc;
using prjMarketPie.DTO;
using prjMarketPie.Services;

namespace prjMarketPie.API;

// 前台公開的市集，不用登入
[Route("api/markets")]
[ApiController]
public class MarketsController : ControllerBase
{
    private readonly MarketPublicService _marketService;

    public MarketsController(MarketPublicService marketService)
    {
        _marketService = marketService;
    }

    // GET: api/markets?keyword=&city=&categoryGroup=&dateFrom=&dateTo=&sort=date&page=1&pageSize=12
    [HttpGet]
    public async Task<ActionResult<MarketListDTO>> GetMarkets([FromQuery] MarketQueryDTO query)
    {
        if (query.DateFrom != null && query.DateTo != null && query.DateTo < query.DateFrom)
        {
            ModelState.AddModelError(nameof(MarketQueryDTO.DateTo), "結束日期不能早於開始日期");
            return ApiValidationResponse.Create(ModelState);
        }

        return await _marketService.GetMarketsAsync(query);
    }

    // GET: api/markets/5
    // 找不到、未上架、已下架或審核未通過都回 404，不透露市集是否存在
    [HttpGet("{id:int}")]
    public async Task<ActionResult<MarketPublicDetailDTO>> GetMarket(int id)
    {
        MarketPublicDetailDTO? market = await _marketService.GetMarketAsync(id);
        if (market == null)
            return Problem(statusCode: StatusCodes.Status404NotFound, title: "找不到這場市集");

        return market;
    }
}
