using Microsoft.AspNetCore.Mvc;
using Reward.Services.Interfaces;
using Reward.Models.DTOs;

namespace Reward.Controllers.MVC
{
    public class HomeController : Controller
    {
        private readonly IMemberService _memberService;
        private readonly ILoyaltyCardService _loyaltyCardService;
        private readonly IPointReasonTemplateService _pointReasonTemplateService;
        private readonly IVoucherService _voucherService;

        public HomeController(IMemberService memberService, ILoyaltyCardService loyaltyCardService, IPointReasonTemplateService pointReasonTemplateService, IVoucherService voucherService)
        {
            _memberService = memberService;
            _loyaltyCardService = loyaltyCardService;
            _pointReasonTemplateService = pointReasonTemplateService;
            _voucherService = voucherService;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Points()
        {
            return View();
        }

        public IActionResult Admin()
        {
            return View();
        }

        // POS銷售頁面
        public IActionResult POS()
        {
            return View();
        }

        public IActionResult ReasonTemplateManagement()
        {
            return View();
        }

        public IActionResult CardTypeManagement()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> SearchMember(string identifier)
        {
            if (string.IsNullOrEmpty(identifier))
            {
                return Json(new { success = false, message = "請輸入會員代碼或電話" });
            }

            // 嘗試精確搜尋
            var exactResult = await _memberService.GetMemberByIdentifierAsync(identifier);
            if (exactResult.Success)
            {
                return Json(new {
                    success = true,
                    data = exactResult.Data,
                    message = exactResult.Message,
                    isExactMatch = true
                });
            }

            // 如果精確搜尋失敗，嘗試模糊搜尋
            var searchResult = await _memberService.SearchMembersAsync(identifier);
            if (searchResult.Success && searchResult.Data != null && searchResult.Data.Any())
            {
                if (searchResult.Data.Count == 1)
                {
                    // 只找到一個會員，直接返回
                    return Json(new {
                        success = true,
                        data = searchResult.Data.First(),
                        message = "找到唯一匹配的會員",
                        isExactMatch = false
                    });
                }
                else
                {
                    // 找到多個會員，返回列表供選擇
                    return Json(new {
                        success = true,
                        data = searchResult.Data,
                        message = $"找到 {searchResult.Data.Count} 位會員，請選擇",
                        isMultipleResults = true
                    });
                }
            }

            return Json(new {
                success = false,
                message = "找不到符合條件的會員"
            });
        }

        [HttpPost]
        [Microsoft.AspNetCore.Mvc.IgnoreAntiforgeryToken]
        public async Task<IActionResult> AddPoints(PointOperationDto operationDto)
        {
            try
            {
                if (operationDto == null)
                {
                    return Json(new { success = false, message = "操作資料不能為空，請檢查 JSON 格式" });
                }

                if (string.IsNullOrEmpty(operationDto.MemberIdentifier))
                {
                    return Json(new { success = false, message = "會員識別碼不能為空" });
                }

                if (operationDto.Points <= 0)
                {
                    return Json(new { success = false, message = "點數必須大於 0" });
                }

                var result = await _memberService.AddPointsAsync(operationDto);
                
                if (result.Success)
                {
                    return Json(new { 
                        success = true, 
                        data = result.Data,
                        message = result.Message 
                    });
                }
                else
                {
                    return Json(new { 
                        success = false, 
                        message = result.Message 
                    });
                }
            }
            catch (Exception ex)
            {
                return Json(new { 
                    success = false, 
                    message = $"加點時發生錯誤: {ex.Message}" 
                });
            }
        }

        [HttpPost]
        [Microsoft.AspNetCore.Mvc.IgnoreAntiforgeryToken]
        public async Task<IActionResult> DeductPoints(PointOperationDto operationDto)
        {
            try
            {
                if (operationDto == null)
                {
                    return Json(new { success = false, message = "操作資料不能為空，請檢查 JSON 格式" });
                }

                if (string.IsNullOrEmpty(operationDto.MemberIdentifier))
                {
                    return Json(new { success = false, message = "會員識別碼不能為空" });
                }

                if (operationDto.Points <= 0)
                {
                    return Json(new { success = false, message = "點數必須大於 0" });
                }

                var result = await _memberService.DeductPointsAsync(operationDto);
                
                if (result.Success)
                {
                    return Json(new { 
                        success = true, 
                        data = result.Data,
                        message = result.Message 
                    });
                }
                else
                {
                    return Json(new { 
                        success = false, 
                        message = result.Message 
                    });
                }
            }
            catch (Exception ex)
            {
                return Json(new { 
                    success = false, 
                    message = $"扣點時發生錯誤: {ex.Message}" 
                });
            }
        }

        [HttpPost]
        [Microsoft.AspNetCore.Mvc.IgnoreAntiforgeryToken]
        public async Task<IActionResult> CreateMember(CreateMemberDto createDto)
        {
            try
            {
                if (createDto == null)
                {
                    return Json(new { success = false, message = "會員資料不能為空，請檢查 JSON 格式" });
                }

                if (string.IsNullOrEmpty(createDto.Name))
                {
                    return Json(new { success = false, message = "會員姓名不能為空" });
                }

                if (string.IsNullOrEmpty(createDto.Phone))
                {
                    return Json(new { success = false, message = "會員電話不能為空" });
                }

                var result = await _memberService.CreateMemberAsync(createDto);
                
                if (result.Success)
                {
                    return Json(new { 
                        success = true, 
                        data = result.Data,
                        message = result.Message 
                    });
                }
                else
                {
                    return Json(new { 
                        success = false, 
                        message = result.Message 
                    });
                }
            }
            catch (Exception ex)
            {
                return Json(new { 
                    success = false, 
                    message = $"建立會員時發生錯誤: {ex.Message}" 
                });
            }
        }

        [HttpPost]
        [Microsoft.AspNetCore.Mvc.IgnoreAntiforgeryToken]
        public async Task<IActionResult> UpdateMember(UpdateMemberRequest request)
        {
            try
            {
                if (request == null)
                {
                    return Json(new { success = false, message = "更新資料不能為空" });
                }

                var updateDto = new UpdateMemberDto
                {
                    Name = request.Name,
                    Email = request.Email,
                    Status = request.Status
                };

                var result = await _memberService.UpdateMemberAsync(request.Id, updateDto);
                
                if (result.Success)
                {
                    return Json(new { 
                        success = true, 
                        data = result.Data,
                        message = result.Message 
                    });
                }
                else
                {
                    return Json(new { 
                        success = false, 
                        message = result.Message 
                    });
                }
            }
            catch (Exception ex)
            {
                return Json(new { 
                    success = false, 
                    message = $"更新會員時發生錯誤: {ex.Message}" 
                });
            }
        }

        [HttpPost]
        [Microsoft.AspNetCore.Mvc.IgnoreAntiforgeryToken]
        public async Task<IActionResult> DeleteMember(DeleteMemberRequest request)
        {
            try
            {
                if (request == null || request.Id <= 0)
                {
                    return Json(new { success = false, message = "會員ID無效" });
                }

                var result = await _memberService.DeleteMemberAsync(request.Id);
                
                if (result.Success)
                {
                    return Json(new { 
                        success = true, 
                        message = result.Message 
                    });
                }
                else
                {
                    return Json(new { 
                        success = false, 
                        message = result.Message 
                    });
                }
            }
            catch (Exception ex)
            {
                return Json(new { 
                    success = false, 
                    message = $"刪除會員時發生錯誤: {ex.Message}" 
                });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetMemberHistory(string identifier, int pageIndex = 1, int pageSize = 20)
        {
            try
            {
                if (string.IsNullOrEmpty(identifier))
                {
                    return Json(new { success = false, message = "請提供會員識別碼" });
                }

                // 先取得會員資訊
                var memberResult = await _memberService.GetMemberByIdentifierAsync(identifier);
                if (!memberResult.Success || memberResult.Data == null)
                {
                    return Json(new { success = false, message = "找不到該會員" });
                }

                var searchDto = new PointTransactionSearchDto
                {
                    MemberId = memberResult.Data.Id,
                    PageIndex = pageIndex,
                    PageSize = pageSize
                };

                var result = await _memberService.GetMemberPointHistoryAsync(searchDto);
                
                if (result.Success)
                {
                    return Json(new { 
                        success = true, 
                        data = result.Data,
                        message = result.Message 
                    });
                }
                else
                {
                    return Json(new { 
                        success = false, 
                        message = result.Message 
                    });
                }
            }
            catch (Exception ex)
            {
                return Json(new { 
                    success = false, 
                    message = $"查詢歷史記錄時發生錯誤: {ex.Message}" 
                });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetMemberStats()
        {
            try
            {
                // 使用新的統計服務取得真實數據
                var memberStats = await _memberService.GetMemberStatsAsync();
                var completedCards = await _loyaltyCardService.GetCompletedCardsCountAsync();
                
                return Json(new { 
                    success = true, 
                    data = new {
                        totalMembers = memberStats.TotalMembers,
                        totalPoints = memberStats.TotalPoints,
                        activeMembers = memberStats.ActiveMembers,
                        newMembers = memberStats.NewMembers,
                        completedCards = completedCards,
                        averagePoints = Math.Round(memberStats.AveragePointsPerMember, 1)
                    },
                    message = "統計資料載入成功" 
                });
            }
            catch (Exception ex)
            {
                return Json(new { 
                    success = false, 
                    message = $"載入統計資料時發生錯誤: {ex.Message}" 
                });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetMembers(int pageIndex = 1, int pageSize = 10, string? keyword = null)
        {
            try
            {
                var searchDto = new MemberSearchDto
                {
                    PageIndex = pageIndex,
                    PageSize = pageSize,
                    Keyword = keyword,
                    Status = 1
                };

                var result = await _memberService.GetMembersAsync(searchDto);
                
                if (result.Success)
                {
                    return Json(new { 
                        success = true, 
                        data = result.Data,
                        message = result.Message 
                    });
                }
                else
                {
                    return Json(new { 
                        success = false, 
                        message = result.Message 
                    });
                }
            }
            catch (Exception ex)
            {
                return Json(new { 
                    success = false, 
                    message = $"查詢會員列表時發生錯誤: {ex.Message}" 
                });
            }
        }

        // ================== 集點卡相關 API ==================

        [HttpGet]
        public async Task<IActionResult> GetMemberCards(string identifier)
        {
            try
            {
                if (string.IsNullOrEmpty(identifier))
                {
                    return Json(new { success = false, message = "請提供會員識別碼" });
                }

                // 先取得會員資訊
                var memberResult = await _memberService.GetMemberByIdentifierAsync(identifier);
                if (!memberResult.Success || memberResult.Data == null)
                {
                    return Json(new { success = false, message = "找不到該會員" });
                }

                var cards = await _loyaltyCardService.GetMemberCardsAsync(memberResult.Data.Id);
                
                return Json(new { 
                    success = true, 
                    data = cards,
                    message = "查詢成功" 
                });
            }
            catch (Exception ex)
            {
                return Json(new { 
                    success = false, 
                    message = $"查詢集點卡時發生錯誤: {ex.Message}" 
                });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetAvailableActivities()
        {
            try
            {
                var activities = await _loyaltyCardService.GetAvailableCardTypesAsync();
                var activeActivities = activities.Where(a => a.IsActive).ToList();
                
                return Json(new { 
                    success = true, 
                    data = activeActivities
                });
            }
            catch (Exception ex)
            {
                return Json(new { 
                    success = false, 
                    message = $"載入活動失敗: {ex.Message}" 
                });
            }
        }

        [HttpPost]
        [Microsoft.AspNetCore.Mvc.IgnoreAntiforgeryToken]
        public async Task<IActionResult> CreateMemberCard(CreateMemberCardRequest request)
        {
            try
            {
                if (string.IsNullOrEmpty(request.MemberIdentifier))
                {
                    return Json(new { success = false, message = "請提供會員識別碼" });
                }

                // 先取得會員資訊
                var memberResult = await _memberService.GetMemberByIdentifierAsync(request.MemberIdentifier);
                if (!memberResult.Success || memberResult.Data == null)
                {
                    return Json(new { success = false, message = "找不到該會員" });
                }

                // 新版邏輯：使用 PointCardId 直接建立
                if (request.PointCardId.HasValue)
                {
                    var card = await _loyaltyCardService.CreateMemberCardByIdAsync(
                        memberResult.Data.Id, 
                        request.PointCardId.Value, 
                        request.Theme ?? "theme-1");
                        
                    return Json(new { 
                        success = true, 
                        data = card,
                        message = "集點卡建立成功" 
                    });
                }
                
                // 舊版邏輯：自訂卡片資料（保持相容性）
                var createRequest = new CreateLoyaltyCardRequest
                {
                    CardName = request.CardName,
                    RequiredStamps = request.RequiredStamps,
                    ExpiryDate = request.ExpiryDate,
                    Theme = request.Theme
                };

                var legacyCard = await _loyaltyCardService.CreateMemberCardAsync(memberResult.Data.Id, createRequest);
                
                return Json(new { 
                    success = true, 
                    data = legacyCard,
                    message = "集點卡建立成功" 
                });
            }
            catch (Exception ex)
            {
                return Json(new { 
                    success = false, 
                    message = $"建立集點卡時發生錯誤: {ex.Message}" 
                });
            }
        }

        [HttpPost]
        [Microsoft.AspNetCore.Mvc.IgnoreAntiforgeryToken]
        public async Task<IActionResult> StampCard(StampCardRequest request)
        {
            try
            {
                // 額外的參數驗證
                if (request.MemberCardProgressId <= 0)
                {
                    return Json(new { 
                        success = false, 
                        message = "無效的集點卡ID" 
                    });
                }

                if (request.StampCount <= 0)
                {
                    return Json(new { 
                        success = false, 
                        message = "蓋章數量必須大於0" 
                    });
                }

                var success = await _loyaltyCardService.StampCardAsync(request);
                
                if (success)
                {
                    return Json(new { 
                        success = true, 
                        message = "蓋章成功" 
                    });
                }
                else
                {
                    return Json(new { 
                        success = false, 
                        message = "蓋章失敗，請檢查集點卡狀態或蓋章數量是否超過限制" 
                    });
                }
            }
            catch (Exception ex)
            {
                // 記錄詳細錯誤信息
                Console.WriteLine($"StampCard API 錯誤: {ex}");
                return Json(new { 
                    success = false, 
                    message = $"蓋章時發生錯誤，請稍後再試或聯繫管理員。詳細錯誤: {ex.Message}" 
                });
            }
        }

        [HttpPost]
        [Microsoft.AspNetCore.Mvc.IgnoreAntiforgeryToken]
        public async Task<IActionResult> ChangeCardTheme(ChangeThemeRequest request)
        {
            try
            {
                var success = await _loyaltyCardService.ChangeCardThemeAsync(request);
                
                if (success)
                {
                    return Json(new { 
                        success = true, 
                        message = "主題變更成功" 
                    });
                }
                else
                {
                    return Json(new { 
                        success = false, 
                        message = "主題變更失敗" 
                    });
                }
            }
            catch (Exception ex)
            {
                return Json(new { 
                    success = false, 
                    message = $"變更主題時發生錯誤: {ex.Message}" 
                });
            }
        }

        [HttpPost]
        [Microsoft.AspNetCore.Mvc.IgnoreAntiforgeryToken]
        public async Task<IActionResult> RedeemCard(RedeemCardRequest request)
        {
            try
            {
                var success = await _loyaltyCardService.RedeemCardAsync(request);

                if (success)
                {
                    return Json(new {
                        success = true,
                        message = "兌換成功"
                    });
                }
                else
                {
                    return Json(new {
                        success = false,
                        message = "兌換失敗，請確認集點卡是否已完成"
                    });
                }
            }
            catch (Exception ex)
            {
                return Json(new {
                    success = false,
                    message = $"兌換時發生錯誤: {ex.Message}"
                });
            }
        }

        [HttpPost]
        [Microsoft.AspNetCore.Mvc.IgnoreAntiforgeryToken]
        public async Task<IActionResult> ResetCardProgress(ResetCardProgressRequest request)
        {
            try
            {
                // 額外的參數驗證
                if (request.MemberCardProgressId <= 0)
                {
                    return Json(new {
                        success = false,
                        message = "無效的集點卡ID"
                    });
                }

                if (request.NewProgress < 0)
                {
                    return Json(new {
                        success = false,
                        message = "新進度不能為負數"
                    });
                }

                var success = await _loyaltyCardService.ResetCardProgressAsync(request);

                if (success)
                {
                    return Json(new {
                        success = true,
                        message = $"已重設進度到第 {request.NewProgress} 章"
                    });
                }
                else
                {
                    return Json(new {
                        success = false,
                        message = "重設進度失敗，請檢查集點卡狀態或新進度是否有效"
                    });
                }
            }
            catch (Exception ex)
            {
                // 記錄詳細錯誤信息
                Console.WriteLine($"ResetCardProgress API 錯誤: {ex}");
                return Json(new {
                    success = false,
                    message = $"重設進度時發生錯誤，請稍後再試或聯繫管理員。詳細錯誤: {ex.Message}"
                });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetCardTypes()
        {
            try
            {
                var cardTypes = await _loyaltyCardService.GetAvailableCardTypesAsync();
                
                return Json(new { 
                    success = true, 
                    data = cardTypes,
                    message = "查詢成功" 
                });
            }
            catch (Exception ex)
            {
                return Json(new { 
                    success = false, 
                    message = $"查詢集點卡類型時發生錯誤: {ex.Message}" 
                });
            }
        }

        // ================== 集點卡類型管理相關 API ==================

        [HttpGet]
        public async Task<IActionResult> GetPointCardTypes(int pageIndex = 1, int pageSize = 10, string? keyword = null, bool? isActive = null)
        {
            try
            {
                var searchDto = new PointCardSearchDto
                {
                    PageIndex = pageIndex,
                    PageSize = pageSize,
                    Keyword = keyword,
                    IsActive = isActive
                };

                var result = await _loyaltyCardService.GetPointCardsAsync(searchDto);
                
                if (result.Success)
                {
                    return Json(new { 
                        success = true, 
                        data = result.Data,
                        message = result.Message 
                    });
                }
                else
                {
                    return Json(new { 
                        success = false, 
                        message = result.Message 
                    });
                }
            }
            catch (Exception ex)
            {
                return Json(new { 
                    success = false, 
                    message = $"查詢集點卡類型時發生錯誤: {ex.Message}" 
                });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetPointCardType(int id)
        {
            try
            {
                var result = await _loyaltyCardService.GetPointCardByIdAsync(id);
                
                if (result.Success)
                {
                    return Json(new { 
                        success = true, 
                        data = result.Data,
                        message = result.Message 
                    });
                }
                else
                {
                    return Json(new { 
                        success = false, 
                        message = result.Message 
                    });
                }
            }
            catch (Exception ex)
            {
                return Json(new { 
                    success = false, 
                    message = $"查詢集點卡類型時發生錯誤: {ex.Message}" 
                });
            }
        }

        [HttpPost]
        [Microsoft.AspNetCore.Mvc.IgnoreAntiforgeryToken]
        public async Task<IActionResult> CreatePointCardType(CreatePointCardDto createDto)
        {
            try
            {
                if (createDto == null)
                {
                    return Json(new { success = false, message = "集點卡類型資料不能為空" });
                }

                if (string.IsNullOrEmpty(createDto.CardName))
                {
                    return Json(new { success = false, message = "集點卡名稱不能為空" });
                }

                if (createDto.RequiredPoints <= 0)
                {
                    return Json(new { success = false, message = "所需點數必須大於0" });
                }

                var result = await _loyaltyCardService.CreatePointCardAsync(createDto, "管理員");
                
                if (result.Success)
                {
                    return Json(new { 
                        success = true, 
                        data = result.Data,
                        message = result.Message 
                    });
                }
                else
                {
                    return Json(new { 
                        success = false, 
                        message = result.Message 
                    });
                }
            }
            catch (Exception ex)
            {
                return Json(new { 
                    success = false, 
                    message = $"建立集點卡類型時發生錯誤: {ex.Message}" 
                });
            }
        }

        [HttpPost]
        [Microsoft.AspNetCore.Mvc.IgnoreAntiforgeryToken]
        public async Task<IActionResult> UpdatePointCardType(int id, UpdatePointCardDto updateDto)
        {
            try
            {
                if (updateDto == null)
                {
                    return Json(new { success = false, message = "更新資料不能為空" });
                }

                if (string.IsNullOrEmpty(updateDto.CardName))
                {
                    return Json(new { success = false, message = "集點卡名稱不能為空" });
                }

                if (updateDto.RequiredPoints <= 0)
                {
                    return Json(new { success = false, message = "所需點數必須大於0" });
                }

                var result = await _loyaltyCardService.UpdatePointCardAsync(id, updateDto, "管理員");
                
                if (result.Success)
                {
                    return Json(new { 
                        success = true, 
                        data = result.Data,
                        message = result.Message 
                    });
                }
                else
                {
                    return Json(new { 
                        success = false, 
                        message = result.Message 
                    });
                }
            }
            catch (Exception ex)
            {
                return Json(new { 
                    success = false, 
                    message = $"更新集點卡類型時發生錯誤: {ex.Message}" 
                });
            }
        }

        [HttpPost]
        [Microsoft.AspNetCore.Mvc.IgnoreAntiforgeryToken]
        public async Task<IActionResult> DeletePointCardType(int id)
        {
            try
            {
                if (id <= 0)
                {
                    return Json(new { success = false, message = "集點卡類型ID無效" });
                }

                var result = await _loyaltyCardService.DeletePointCardAsync(id);
                
                if (result.Success)
                {
                    return Json(new { 
                        success = true, 
                        message = result.Message 
                    });
                }
                else
                {
                    return Json(new { 
                        success = false, 
                        message = result.Message 
                    });
                }
            }
            catch (Exception ex)
            {
                return Json(new { 
                    success = false, 
                    message = $"刪除集點卡類型時發生錯誤: {ex.Message}" 
                });
            }
        }

        // ================== 備註模板相關 API ==================

        [HttpGet]
        public async Task<IActionResult> GetPointReasonTemplates(int operationType)
        {
            try
            {
                var templates = await _pointReasonTemplateService.GetTemplatesForOperationAsync(operationType);
                return Json(new
                {
                    success = true,
                    data = templates,
                    message = "查詢成功"
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"GetPointReasonTemplates API 錯誤: {ex}");
                return Json(new
                {
                    success = false,
                    message = $"查詢備註模板時發生錯誤: {ex.Message}"
                });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetAllPointReasonTemplates()
        {
            try
            {
                var templates = await _pointReasonTemplateService.GetAllTemplatesAsync();
                return Json(new
                {
                    success = true,
                    data = templates,
                    message = "查詢成功"
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"GetAllPointReasonTemplates API 錯誤: {ex}");
                return Json(new
                {
                    success = false,
                    message = $"查詢所有備註模板時發生錯誤: {ex.Message}"
                });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetPointReasonTemplate(int id)
        {
            try
            {
                var template = await _pointReasonTemplateService.GetTemplateByIdAsync(id);
                if (template != null)
                {
                    return Json(new
                    {
                        success = true,
                        data = template,
                        message = "查詢成功"
                    });
                }
                else
                {
                    return Json(new { success = false, message = "找不到指定的備註模板" });
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"GetPointReasonTemplate API 錯誤: {ex}");
                return Json(new
                {
                    success = false,
                    message = $"查詢備註模板時發生錯誤: {ex.Message}"
                });
            }
        }

        [HttpGet]
        public async Task<IActionResult> SearchPointReasonTemplates(int pageIndex = 1, int pageSize = 20, int? operationType = null, bool? isActive = null)
        {
            try
            {
                var searchDto = new PointReasonTemplateSearchDto
                {
                    PageIndex = pageIndex,
                    PageSize = pageSize,
                    OperationType = operationType,
                    IsActive = isActive
                };

                var (items, totalCount) = await _pointReasonTemplateService.SearchTemplatesAsync(searchDto);
                
                return Json(new
                {
                    success = true,
                    data = new
                    {
                        items = items,
                        totalCount = totalCount,
                        pageIndex = pageIndex,
                        pageSize = pageSize
                    },
                    message = "查詢成功"
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"SearchPointReasonTemplates API 錯誤: {ex}");
                return Json(new
                {
                    success = false,
                    message = $"搜尋備註模板時發生錯誤: {ex.Message}"
                });
            }
        }

        [HttpPost]
        [Microsoft.AspNetCore.Mvc.IgnoreAntiforgeryToken]
        public async Task<IActionResult> CreatePointReasonTemplate(CreatePointReasonTemplateDto createDto)
        {
            try
            {
                if (string.IsNullOrEmpty(createDto.ReasonText))
                {
                    return Json(new { success = false, message = "備註內容不能為空" });
                }

                var template = await _pointReasonTemplateService.CreateTemplateAsync(createDto);
                return Json(new
                {
                    success = true,
                    data = template,
                    message = "建立成功"
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"CreatePointReasonTemplate API 錯誤: {ex}");
                return Json(new
                {
                    success = false,
                    message = $"建立備註模板時發生錯誤: {ex.Message}"
                });
            }
        }

        [HttpPost]
        [Microsoft.AspNetCore.Mvc.IgnoreAntiforgeryToken]
        public async Task<IActionResult> UpdatePointReasonTemplate(int id, UpdatePointReasonTemplateDto updateDto)
        {
            try
            {
                if (string.IsNullOrEmpty(updateDto.ReasonText))
                {
                    return Json(new { success = false, message = "備註內容不能為空" });
                }

                var template = await _pointReasonTemplateService.UpdateTemplateAsync(id, updateDto);
                if (template != null)
                {
                    return Json(new
                    {
                        success = true,
                        data = template,
                        message = "更新成功"
                    });
                }
                else
                {
                    return Json(new { success = false, message = "找不到指定的備註模板" });
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"UpdatePointReasonTemplate API 錯誤: {ex}");
                return Json(new
                {
                    success = false,
                    message = $"更新備註模板時發生錯誤: {ex.Message}"
                });
            }
        }

        [HttpPost]
        [Microsoft.AspNetCore.Mvc.IgnoreAntiforgeryToken]
        public async Task<IActionResult> DeletePointReasonTemplate(int id)
        {
            try
            {
                var success = await _pointReasonTemplateService.DeleteTemplateAsync(id);
                if (success)
                {
                    return Json(new
                    {
                        success = true,
                        message = "刪除成功"
                    });
                }
                else
                {
                    return Json(new { success = false, message = "找不到指定的備註模板或刪除失敗" });
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"DeletePointReasonTemplate API 錯誤: {ex}");
                return Json(new
                {
                    success = false,
                    message = $"刪除備註模板時發生錯誤: {ex.Message}"
                });
            }
        }

        [HttpPost]
        [Microsoft.AspNetCore.Mvc.IgnoreAntiforgeryToken]
        public async Task<IActionResult> TogglePointReasonTemplate(int id)
        {
            try
            {
                var success = await _pointReasonTemplateService.ToggleActiveStatusAsync(id);
                if (success)
                {
                    return Json(new
                    {
                        success = true,
                        message = "狀態切換成功"
                    });
                }
                else
                {
                    return Json(new { success = false, message = "找不到指定的備註模板或切換失敗" });
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"TogglePointReasonTemplate API 錯誤: {ex}");
                return Json(new
                {
                    success = false,
                    message = $"切換備註模板狀態時發生錯誤: {ex.Message}"
                });
            }
        }

        // ================== Request DTOs ==================

        public class CreateMemberCardRequest
        {
            public string MemberIdentifier { get; set; } = string.Empty;
            public string CardName { get; set; } = string.Empty;
            public int RequiredStamps { get; set; } = 10;
            public string? ExpiryDate { get; set; }
            public string Theme { get; set; } = "theme-1";
            public int? PointCardId { get; set; }  // 新增：直接選擇活動ID
        }

        public class UpdateMemberRequest
        {
            public int Id { get; set; }
            public string Name { get; set; } = string.Empty;
            public string? Email { get; set; }
            public int Status { get; set; }
        }

        public class DeleteMemberRequest
        {
            public int Id { get; set; }
        }

        // ==================== 抵用券相關 Actions ====================

        /// <summary>
        /// 抵用券管理頁面
        /// </summary>
        public IActionResult VoucherManagement()
        {
            return View();
        }

        /// <summary>
        /// 取得會員抵用券列表
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetMemberVouchers(string memberIdentifier)
        {
            try
            {
                var result = await _voucherService.GetMemberVouchersAsync(memberIdentifier);
                return Json(new
                {
                    success = result.Success,
                    data = result.Data,
                    message = result.Message
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"查詢會員抵用券時發生錯誤: {ex.Message}" });
            }
        }

        /// <summary>
        /// 取得啟用中的抵用券範本(供兌換用)
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetActiveVoucherTemplates()
        {
            try
            {
                var result = await _voucherService.GetActiveVoucherTemplatesAsync();
                return Json(new
                {
                    success = result.Success,
                    data = result.Data,
                    message = result.Message
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"查詢抵用券範本時發生錯誤: {ex.Message}" });
            }
        }

        /// <summary>
        /// 點數兌換抵用券
        /// </summary>
        [HttpPost]
        [Microsoft.AspNetCore.Mvc.IgnoreAntiforgeryToken]
        public async Task<IActionResult> ExchangeVoucher([FromBody] ExchangeVoucherRequest request)
        {
            try
            {
                if (request == null || string.IsNullOrEmpty(request.MemberIdentifier))
                {
                    return Json(new { success = false, message = "會員識別碼不能為空" });
                }

                var result = await _voucherService.ExchangeVoucherAsync(request);
                return Json(new
                {
                    success = result.Success,
                    data = result.Data,
                    message = result.Message
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"兌換抵用券時發生錯誤: {ex.Message}" });
            }
        }

        /// <summary>
        /// 手動發放抵用券
        /// </summary>
        [HttpPost]
        [Microsoft.AspNetCore.Mvc.IgnoreAntiforgeryToken]
        public async Task<IActionResult> IssueVoucher([FromBody] IssueVoucherRequest request)
        {
            try
            {
                if (request == null || string.IsNullOrEmpty(request.MemberIdentifier))
                {
                    return Json(new { success = false, message = "會員識別碼不能為空" });
                }

                var result = await _voucherService.IssueVoucherAsync(request);
                return Json(new
                {
                    success = result.Success,
                    data = result.Data,
                    message = result.Message
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"發放抵用券時發生錯誤: {ex.Message}" });
            }
        }

        /// <summary>
        /// 作廢抵用券
        /// </summary>
        [HttpPost]
        [Microsoft.AspNetCore.Mvc.IgnoreAntiforgeryToken]
        public async Task<IActionResult> VoidVoucher([FromBody] VoidVoucherRequest request)
        {
            try
            {
                if (request == null)
                {
                    return Json(new { success = false, message = "請求資料不能為空" });
                }

                var result = await _voucherService.VoidVoucherAsync(request);
                return Json(new
                {
                    success = result.Success,
                    data = result.Data,
                    message = result.Message
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"作廢抵用券時發生錯誤: {ex.Message}" });
            }
        }

        /// <summary>
        /// 使用抵用券
        /// </summary>
        [HttpPost]
        [Microsoft.AspNetCore.Mvc.IgnoreAntiforgeryToken]
        public async Task<IActionResult> UseVoucher([FromBody] UseVoucherRequest request)
        {
            try
            {
                if (request == null)
                {
                    return Json(new { success = false, message = "請求資料不能為空" });
                }

                var result = await _voucherService.UseVoucherAsync(request);
                return Json(new
                {
                    success = result.Success,
                    data = result.Data,
                    message = result.Message
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"使用抵用券時發生錯誤: {ex.Message}" });
            }
        }

        /// <summary>
        /// 取得抵用券範本列表(管理用)
        /// </summary>
        [HttpPost]
        [Microsoft.AspNetCore.Mvc.IgnoreAntiforgeryToken]
        public async Task<IActionResult> GetVoucherTemplates(VoucherTemplateSearchDto searchDto)
        {
            try
            {
                searchDto ??= new VoucherTemplateSearchDto();
                var result = await _voucherService.GetVoucherTemplatesAsync(searchDto);
                return Json(new
                {
                    success = result.Success,
                    data = result.Data,
                    message = result.Message
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"查詢抵用券範本時發生錯誤: {ex.Message}" });
            }
        }

        /// <summary>
        /// 取得單一抵用券範本
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetVoucherTemplate(int id)
        {
            try
            {
                var result = await _voucherService.GetVoucherTemplateByIdAsync(id);
                return Json(new
                {
                    success = result.Success,
                    data = result.Data,
                    message = result.Message
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"查詢抵用券範本時發生錯誤: {ex.Message}" });
            }
        }

        /// <summary>
        /// 建立抵用券範本
        /// </summary>
        [HttpPost]
        [Microsoft.AspNetCore.Mvc.IgnoreAntiforgeryToken]
        public async Task<IActionResult> CreateVoucherTemplate(CreateVoucherTemplateDto dto)
        {
            try
            {
                if (dto == null)
                {
                    return Json(new { success = false, message = "範本資料不能為空" });
                }

                var result = await _voucherService.CreateVoucherTemplateAsync(dto, "Admin");
                return Json(new
                {
                    success = result.Success,
                    data = result.Data,
                    message = result.Message
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"建立抵用券範本時發生錯誤: {ex.Message}" });
            }
        }

        /// <summary>
        /// 更新抵用券範本
        /// </summary>
        [HttpPost]
        [Microsoft.AspNetCore.Mvc.IgnoreAntiforgeryToken]
        public async Task<IActionResult> UpdateVoucherTemplate(int id, UpdateVoucherTemplateDto dto)
        {
            try
            {
                if (dto == null)
                {
                    return Json(new { success = false, message = "範本資料不能為空" });
                }

                var result = await _voucherService.UpdateVoucherTemplateAsync(id, dto, "Admin");
                return Json(new
                {
                    success = result.Success,
                    data = result.Data,
                    message = result.Message
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"更新抵用券範本時發生錯誤: {ex.Message}" });
            }
        }

        /// <summary>
        /// 刪除抵用券範本
        /// </summary>
        [HttpPost]
        [Microsoft.AspNetCore.Mvc.IgnoreAntiforgeryToken]
        public async Task<IActionResult> DeleteVoucherTemplate(int id)
        {
            try
            {
                var result = await _voucherService.DeleteVoucherTemplateAsync(id);
                return Json(new
                {
                    success = result.Success,
                    data = result.Data,
                    message = result.Message
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"刪除抵用券範本時發生錯誤: {ex.Message}" });
            }
        }
    }
}