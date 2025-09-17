using Microsoft.AspNetCore.Mvc;
using Reward.Models.DTOs;
using Reward.Services.Interfaces;

namespace Reward.Controllers.MVC
{
    [Route("[controller]")]
    public class SalesController : Controller
    {
        private readonly ISalesService _salesService;
        private readonly IProductService _productService;
        private readonly IMemberService _memberService;
        private readonly ILogger<SalesController> _logger;

        public SalesController(
            ISalesService salesService,
            IProductService productService,
            IMemberService memberService,
            ILogger<SalesController> logger)
        {
            _salesService = salesService;
            _productService = productService;
            _memberService = memberService;
            _logger = logger;
        }

        [HttpPost("checkout")]
        public async Task<IActionResult> Checkout([FromBody] CheckoutRequestDto request)
        {
            try
            {
                _logger.LogInformation($"開始處理結帳請求，會員ID: {request.MemberId}, 總金額: {request.TotalAmount}, 點數: {request.ManualPoints}");

                var result = await _salesService.ProcessCheckoutAsync(request);
                
                if (result.IsSuccess)
                {
                    _logger.LogInformation($"結帳成功，銷售ID: {result.SaleId}");
                }

                return Json(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "結帳處理失敗");
                return Json(new CheckoutResponseDto
                {
                    IsSuccess = false,
                    Message = $"結帳失敗：{ex.Message}"
                });
            }
        }

        [HttpPost("calculate-points")]
        public async Task<IActionResult> CalculatePoints([FromBody] List<CartItemDto> cartItems)
        {
            try
            {
                var calculation = await _productService.CalculatePointsAsync(cartItems);
                return Json(calculation);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "點數計算失敗");
                return Json(new { error = ex.Message });
            }
        }

        [HttpGet("products")]
        public async Task<IActionResult> GetProducts([FromQuery] string? category = null)
        {
            try
            {
                var products = await _productService.GetActiveProductsByCategoryAsync(category);
                return Json(products);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "取得商品列表失敗");
                return Json(new { error = ex.Message });
            }
        }

        [HttpGet("search-member")]
        public async Task<IActionResult> SearchMember([FromQuery] string identifier)
        {
            try
            {
                if (string.IsNullOrEmpty(identifier))
                {
                    return Json(new { error = "請輸入會員電話或代碼" });
                }

                var memberResult = await _memberService.GetMemberByIdentifierAsync(identifier);
                var member = memberResult.Data;
                
                if (member == null)
                {
                    return Json(new { error = "找不到會員資料" });
                }

                return Json(new
                {
                    success = true,
                    member = new
                    {
                        id = member.Id,
                        name = member.Name,
                        memberCode = member.MemberCode,
                        phone = member.Phone,
                        currentPoints = member.CurrentPoints
                    }
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "搜尋會員失敗");
                return Json(new { error = ex.Message });
            }
        }
    }
}