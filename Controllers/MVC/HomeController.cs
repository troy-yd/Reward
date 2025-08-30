using Microsoft.AspNetCore.Mvc;
using Reward.Services.Interfaces;
using Reward.Models.DTOs;

namespace Reward.Controllers.MVC
{
    public class HomeController : Controller
    {
        private readonly IMemberService _memberService;

        public HomeController(IMemberService memberService)
        {
            _memberService = memberService;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult POS()
        {
            return View();
        }

        public IActionResult Admin()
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

            var result = await _memberService.GetMemberByIdentifierAsync(identifier);
            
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
    }
}