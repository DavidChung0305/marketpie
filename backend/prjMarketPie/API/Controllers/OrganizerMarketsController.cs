using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using prjMarketPie.DTO;
using prjMarketPie.Models;
using prjMarketPie.Services;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace prjMarketPie.API.Controllers
{
    [Route("api/organizer/markets")]
    [ApiController]
    public class OrganizerMarketsController : ControllerBase
    {
        private readonly MarketpiedbContext _context;
        private readonly CCurrentPersonService _currentPersonService;
        private readonly OrganizerMarketService _marketService;

        public OrganizerMarketsController(
            MarketpiedbContext context,
            CCurrentPersonService currentPersonService,
            OrganizerMarketService marketService)
        {
            _context = context;
            _currentPersonService = currentPersonService;
            _marketService = marketService;
        }

        // POST: api/organizer/markets/drafts
        [HttpPost("drafts")]
        public async Task<IActionResult> CreateDraft(
            [FromBody] OrganizerMarketDraftCreateDTO dto)
        {
            // 1. 確認登入
            int? accountId = _currentPersonService.GetAccountId(CEnums.LoginType.User);

            if (accountId == null)
                return Unauthorized("請先登入");

            // 2. 確認主辦方身分
            Organizer? organizer = await _context.Organizers
                .FirstOrDefaultAsync(o => o.AccountId == accountId.Value);

            if (organizer == null || organizer.RoleId != 5)
                return StatusCode(403, "沒有主辦方權限");

            // 3. 檢查市集名稱
            if (string.IsNullOrWhiteSpace(dto.MarketName))
                return BadRequest("請輸入市集名稱");

            // 4. 呼叫Service建立市集草稿
            Market market;

            try
            {
                market = await _marketService.CreateDraftAsync(
                    organizer.OrganizerId, dto);
            }
            catch (System.ComponentModel.DataAnnotations.ValidationException ex)
            {
                return BadRequest(new
                {
                    message = "草稿資料驗證失敗",
                    errors = ex.Message.Split('；')
                });
            }

            // 5. 回傳結果
            return StatusCode(201, new
            {
                marketId = market.MarketId,
                marketNo = market.MarketNo,
                marketName = market.MarketName,
                reviewStatus = market.ReviewStatus,
                message = "草稿建立成功"
            });

            // 5. 回傳建立結果
            //return CreatedAtAction(
            //    nameof(CreateDraft),
            //    new { id = market.MarketId },
            //    new
            //    {
            //        marketId = market.MarketId,
            //        marketNo = market.MarketNo,
            //        marketName = market.MarketName,
            //        reviewStatus = market.ReviewStatus,
            //        message = "草稿建立成功"
            //    });
        }


        // DELETE: api/organizer/markets/{id}/draft
        [HttpDelete("{id:int}/draft")]
        public async Task<IActionResult> DeleteDraft(int id)
        {
            // 1. 確認登入
            int? accountId = _currentPersonService.GetAccountId(CEnums.LoginType.User);

            if (accountId == null)
                return Unauthorized("請先登入");

            // 2. 確認主辦方身分
            Organizer? organizer = await _context.Organizers
                .FirstOrDefaultAsync(o => o.AccountId == accountId.Value);

            if (organizer == null || organizer.RoleId != 5)
                return StatusCode(403, "沒有主辦方權限");

            try
            {
                bool deleted = await _marketService.DeleteDraftAsync(
                    organizer.OrganizerId,
                    id
                );

                if (!deleted)
                    return NotFound(new
                    {
                        message = "找不到指定的市集草稿"
                    });

                return NoContent();
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new
                {
                    message = ex.Message
                });
            }
        }


        // GET: api/organizer/markets
        [HttpGet]
        public async Task<IActionResult> GetMarkets()
        {
            // 1. 確認登入
            int? accountId = _currentPersonService.GetAccountId(
                CEnums.LoginType.User
            );

            if (accountId == null)
                return Unauthorized("請先登入");

            // 2. 確認主辦方身分
            Organizer? organizer = await _context.Organizers
                .AsNoTracking()
                .FirstOrDefaultAsync(o => o.AccountId == accountId.Value);

            if (organizer == null)
                return StatusCode(403, "沒有主辦方權限");

            // 3. 呼叫 Service
            List<OrganizerMarketListDTO> markets =
                await _marketService.GetMarketsAsync(organizer.OrganizerId);

            // 4. 回傳資料
            return Ok(markets);
        }


        // GET: api/organizer/markets/{id}
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetMarketById(int id)
        {
            int? accountId = _currentPersonService.GetAccountId(
                CEnums.LoginType.User
            );

            if (accountId == null)
                return Unauthorized("請先登入");

            Organizer? organizer = await _context.Organizers
                .AsNoTracking()
                .FirstOrDefaultAsync(o => o.AccountId == accountId.Value);

            if (organizer == null)
                return StatusCode(403, "沒有主辦方權限");

            OrganizerMarketDetailDTO? market =
                await _marketService.GetMarketByIdAsync(
                    organizer.OrganizerId, id);

            if (market == null)
                return NotFound("找不到此市集");

            return Ok(market);
        }


        // PUT: api/organizer/markets/{id}/draft
        [HttpPut("{id:int}/draft")]
        public async Task<IActionResult> UpdateDraft(
            int id,
            [FromBody] OrganizerMarketDraftUpdateDTO dto)
        {
            // 1. 確認登入
            int? accountId = _currentPersonService.GetAccountId(
                CEnums.LoginType.User
            );

            if (accountId == null)
                return Unauthorized("請先登入");

            // 2. 確認主辦方身分
            Organizer? organizer = await _context.Organizers
                .AsNoTracking()
                .FirstOrDefaultAsync(o => o.AccountId == accountId.Value);

            if (organizer == null)
                return StatusCode(403, "沒有主辦方權限");

            // 3. 檢查市集名稱
            if (string.IsNullOrWhiteSpace(dto.MarketName))
                return BadRequest("請輸入市集名稱");

            // 4. 呼叫 Service 修改草稿
            try
            {
                Market? market = await _marketService.UpdateDraftAsync(
                    organizer.OrganizerId,
                    id,
                    dto
                );

                if (market == null)
                    return NotFound("找不到此市集");

                // 5. 回傳修改結果
                return Ok(new
                {
                    marketId = market.MarketId,
                    marketNo = market.MarketNo,
                    marketName = market.MarketName,
                    reviewStatus = market.ReviewStatus,
                    updatedTime = market.UpdatedTime,
                    message = "草稿修改成功"
                });
            }
            catch (System.ComponentModel.DataAnnotations.ValidationException ex)
            {
                return BadRequest(new
                {
                    message = "草稿資料驗證失敗",
                    errors = ex.Message.Split('；')
                });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new
                {
                    message = ex.Message
                });
            }
        }


        // PUT: api/organizer/markets/{id}/booths
        [HttpPut("{id:int}/booths")]
        public async Task<IActionResult> UpdateBooths(
            int id,
            [FromBody] OrganizerMarketBoothsUpdateDTO dto)
        {
            // 1. 確認登入
            int? accountId = _currentPersonService.GetAccountId(
                CEnums.LoginType.User
            );

            if (accountId == null)
                return Unauthorized("請先登入");

            // 2. 確認主辦方身分
            Organizer? organizer = await _context.Organizers
                .AsNoTracking()
                .FirstOrDefaultAsync(o => o.AccountId == accountId.Value);

            if (organizer == null)
                return StatusCode(403, "沒有主辦方權限");

            try
            {
                // 2. 呼叫 Service 更新攤位編號
                bool success = await _marketService.UpdateMarketBoothsAsync(
                    organizer.OrganizerId,
                    id,
                    dto);

                // 3. 找不到市集
                if (!success)
                {
                    return NotFound(new
                    {
                        message = "找不到此市集"
                    });
                }

                // 4. 更新成功
                return Ok(new
                {
                    marketId = id,
                    message = "攤位編號更新成功"
                });
            }
            catch (System.ComponentModel.DataAnnotations.ValidationException ex)
            {
                return BadRequest(new
                {
                    message = "攤位編號驗證失敗",
                    errors = ex.Message.Split('；')
                });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new
                {
                    message = ex.Message
                });
            }
        }


        // PUT: api/organizer/markets/22/booth-layout
        [HttpPut("{id:int}/booth-layout")]
        public async Task<IActionResult> UpdateBoothLayout(
            int id,
            [FromBody] OrganizerMarketBoothLayoutUpdateDTO dto)
        {
            // 1. 確認登入
            int? accountId = _currentPersonService.GetAccountId(
                CEnums.LoginType.User
            );

            if (accountId == null)
                return Unauthorized("請先登入");

            // 2. 確認主辦方身分
            Organizer? organizer = await _context.Organizers
                .AsNoTracking()
                .FirstOrDefaultAsync(o => o.AccountId == accountId.Value);

            if (organizer == null)
                return StatusCode(403, "沒有主辦方權限");

            // 2. 呼叫 Service 更新攤位配置圖
            try
            {
                bool success = await _marketService.UpdateMarketBoothLayoutAsync(
                    organizer.OrganizerId,
                    id,
                    dto);

                if (!success)
                {
                    return NotFound(new
                    {// 3. 找不到市集或不屬於此主辦方
                        message = "找不到此市集"
                    });
                }
                // 4. 更新成功
                return Ok(new
                {
                    marketId = id,
                    message = "攤位配置圖更新成功"
                });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new
                {
                    message = ex.Message
                });
            }
        }


        // POST: api/organizer/markets/{id}/submit
        [HttpPost("{id:int}/submit")]
        public async Task<IActionResult> SubmitMarket(int id)
        {
            // 1. 確認登入
            int? accountId = _currentPersonService.GetAccountId(
                CEnums.LoginType.User);

            if (accountId == null)
                return Unauthorized("請先登入");

            // 2. 確認主辦方身分
            Organizer? organizer = await _context.Organizers
                .AsNoTracking()
                .FirstOrDefaultAsync(o =>
                    o.AccountId == accountId.Value);

            if (organizer == null)
                return StatusCode(403, "沒有主辦方權限");

            try
            {
                // 3. 送出審核
                Market? market = await _marketService.SubmitMarketAsync(
                    organizer.OrganizerId,
                    id);

                if (market == null)
                    return NotFound("找不到此市集");

                // 4. 回傳結果
                return Ok(new
                {
                    marketId = market.MarketId,
                    marketNo = market.MarketNo,
                    marketName = market.MarketName,
                    reviewStatus = market.ReviewStatus,
                    message = "市集已送出審核"
                });
            }
            catch (System.ComponentModel.DataAnnotations.ValidationException ex)
            {
                return BadRequest(new
                {
                    message = ex.Message,
                    errors = ex.Message.Split('；')
                });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new
                {
                    message = ex.Message
                });
            }
        }


        //上下架共用方法
        private async Task<IActionResult> ChangePublishStatus(
    int id,
    bool publish)
        {
            int? accountId = _currentPersonService.GetAccountId(
                CEnums.LoginType.User);

            if (accountId == null)
                return Unauthorized("請先登入");

            Organizer? organizer = await _context.Organizers
                .AsNoTracking()
                .FirstOrDefaultAsync(o =>
                    o.AccountId == accountId.Value);

            if (organizer == null)
                return StatusCode(403, "沒有主辦方權限");

            var result = await _marketService.ChangePublishStatusAsync(
                organizer.OrganizerId,
                id,
                publish);

            if (result.Code == 404)
                return NotFound(new { message = result.Message });

            if (result.Code == 409)
                return Conflict(new { message = result.Message });

            return Ok(new
            {
                marketId = id,
                status = publish ? 1 : 2,
                message = result.Message
            });
        }

        // PUT: api/organizer/markets/{id}/unpublish
        [HttpPut("{id:int}/unpublish")]
        public async Task<IActionResult> UnpublishMarket(int id)
        {
            return await ChangePublishStatus(id, false);
        }

        // PUT: api/organizer/markets/{id}/republish
        [HttpPut("{id:int}/republish")]
        public async Task<IActionResult> RepublishMarket(int id)
        {
            return await ChangePublishStatus(id, true);
        }





    }
}
