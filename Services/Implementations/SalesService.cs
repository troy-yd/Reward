using Reward.Models.DTOs;
using Reward.Models.Entities;
using Reward.Repositories.Interfaces;
using Reward.Services.Interfaces;

namespace Reward.Services.Implementations
{
    public class SalesService : ISalesService
    {
        private readonly ISalesRepository _salesRepository;
        private readonly IMemberService _memberService;
        private readonly ILogger<SalesService> _logger;

        public SalesService(
            ISalesRepository salesRepository,
            IMemberService memberService,
            ILogger<SalesService> logger)
        {
            _salesRepository = salesRepository;
            _memberService = memberService;
            _logger = logger;
        }

        public async Task<CheckoutResponseDto> ProcessCheckoutAsync(CheckoutRequestDto request)
        {
            try
            {
                // 建立銷售記錄
                var sale = new Sale
                {
                    Id = Guid.NewGuid(),
                    MemberId = request.MemberId,
                    TotalAmount = request.TotalAmount,
                    PointsEarned = request.ManualPoints,
                    PaymentMethod = request.PaymentMethod,
                    SaleDate = DateTime.Now,
                    Notes = request.Notes,
                    CreateTime = DateTime.Now,
                    CreatedBy = "System"
                };

                // 建立銷售明細
                sale.SaleItems = request.Items.Select(item => new SaleItem
                {
                    Id = Guid.NewGuid(),
                    SaleId = sale.Id,
                    ProductId = item.ProductId,
                    ProductName = item.ProductName,
                    UnitPrice = item.UnitPrice,
                    Quantity = item.Quantity,
                    SubTotal = item.SubTotal,
                    ItemPoints = item.FixedPoints * item.Quantity
                }).ToList();

                // 儲存銷售記錄
                var saleId = await _salesRepository.CreateSaleAsync(sale);

                // 如果有會員，更新會員點數
                if (request.MemberId.HasValue && request.ManualPoints > 0)
                {
                    var pointOperationDto = new PointOperationDto
                    {
                        MemberIdentifier = request.MemberId.Value.ToString(),
                        Points = request.ManualPoints,
                        Description = "銷售消費",
                        OperatorName = "System"
                    };
                    await _memberService.AddPointsAsync(pointOperationDto);
                    _logger.LogInformation($"已為會員 {request.MemberId} 增加 {request.ManualPoints} 點數");
                }

                return new CheckoutResponseDto
                {
                    IsSuccess = true,
                    Message = "結帳成功",
                    SaleId = saleId,
                    PointsEarned = request.ManualPoints,
                    TotalAmount = request.TotalAmount
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "結帳處理失敗");
                return new CheckoutResponseDto
                {
                    IsSuccess = false,
                    Message = $"結帳失敗：{ex.Message}"
                };
            }
        }

        public async Task<Sale?> GetSaleByIdAsync(Guid id)
        {
            return await _salesRepository.GetSaleByIdAsync(id);
        }

        public async Task<IEnumerable<Sale>> GetSalesByMemberIdAsync(Guid memberId)
        {
            return await _salesRepository.GetSalesByMemberIdAsync(memberId);
        }

        public async Task<IEnumerable<Sale>> GetSalesByDateRangeAsync(DateTime startDate, DateTime endDate)
        {
            return await _salesRepository.GetSalesByDateRangeAsync(startDate, endDate);
        }

        public async Task<decimal> GetTotalSalesAsync(DateTime? startDate = null, DateTime? endDate = null)
        {
            return await _salesRepository.GetTotalSalesAsync(startDate, endDate);
        }

        public async Task<int> GetSalesCountAsync(DateTime? startDate = null, DateTime? endDate = null)
        {
            return await _salesRepository.GetSalesCountAsync(startDate, endDate);
        }
    }
}