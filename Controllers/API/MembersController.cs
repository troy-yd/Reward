using Microsoft.AspNetCore.Mvc;
using Reward.Models.DTOs;
using Reward.Services.Interfaces;

namespace Reward.Controllers.API
{
    [ApiController]
    [Route("api/v1/[controller]")]
    [Produces("application/json")]
    public class MembersController : ControllerBase
    {
        private readonly IMemberService _memberService;

        public MembersController(IMemberService memberService)
        {
            _memberService = memberService;
        }

        /// <summary>
        /// 根據電話號碼或會員代碼查詢會員
        /// </summary>
        [HttpGet("search/{identifier}")]
        public async Task<ActionResult<ApiResponseDto<MemberDto>>> GetMemberByIdentifier(string identifier)
        {
            var result = await _memberService.GetMemberByIdentifierAsync(identifier);
            
            if (!result.Success)
            {
                return result.ErrorCode switch
                {
                    "MEMBER_NOT_FOUND" => NotFound(result),
                    _ => BadRequest(result)
                };
            }

            return Ok(result);
        }

        /// <summary>
        /// 取得會員列表
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<ApiResponseDto<PaginatedResponse<MemberDto>>>> GetMembers([FromQuery] MemberSearchDto searchDto)
        {
            var result = await _memberService.GetMembersAsync(searchDto);
            return Ok(result);
        }

        /// <summary>
        /// 建立新會員
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<ApiResponseDto<MemberDto>>> CreateMember([FromBody] CreateMemberDto createDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ApiResponseDto<MemberDto>.ErrorResult("輸入資料有誤", "INVALID_INPUT"));
            }

            var result = await _memberService.CreateMemberAsync(createDto);
            
            if (!result.Success)
            {
                return result.ErrorCode switch
                {
                    "PHONE_EXISTS" => Conflict(result),
                    _ => BadRequest(result)
                };
            }

            return CreatedAtAction(nameof(GetMemberByIdentifier), 
                new { identifier = result.Data!.MemberCode }, result);
        }

        /// <summary>
        /// 會員加點
        /// </summary>
        [HttpPost("add-points")]
        public async Task<ActionResult<ApiResponseDto<MemberDto>>> AddPoints([FromBody] PointOperationDto operationDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ApiResponseDto<MemberDto>.ErrorResult("輸入資料有誤", "INVALID_INPUT"));
            }

            var result = await _memberService.AddPointsAsync(operationDto);
            
            if (!result.Success)
            {
                return result.ErrorCode switch
                {
                    "MEMBER_NOT_FOUND" => NotFound(result),
                    "INVALID_POINTS" => BadRequest(result),
                    _ => BadRequest(result)
                };
            }

            return Ok(result);
        }

        /// <summary>
        /// 會員扣點
        /// </summary>
        [HttpPost("deduct-points")]
        public async Task<ActionResult<ApiResponseDto<MemberDto>>> DeductPoints([FromBody] PointOperationDto operationDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ApiResponseDto<MemberDto>.ErrorResult("輸入資料有誤", "INVALID_INPUT"));
            }

            var result = await _memberService.DeductPointsAsync(operationDto);
            
            if (!result.Success)
            {
                return result.ErrorCode switch
                {
                    "MEMBER_NOT_FOUND" => NotFound(result),
                    "INVALID_POINTS" or "INSUFFICIENT_POINTS" => BadRequest(result),
                    _ => BadRequest(result)
                };
            }

            return Ok(result);
        }

        /// <summary>
        /// 更新會員資料
        /// </summary>
        [HttpPut("{id}")]
        public async Task<ActionResult<ApiResponseDto<MemberDto>>> UpdateMember(int id, [FromBody] UpdateMemberDto updateDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ApiResponseDto<MemberDto>.ErrorResult("輸入資料有誤", "INVALID_INPUT"));
            }

            var result = await _memberService.UpdateMemberAsync(id, updateDto);
            
            if (!result.Success)
            {
                return result.ErrorCode switch
                {
                    "MEMBER_NOT_FOUND" => NotFound(result),
                    _ => BadRequest(result)
                };
            }

            return Ok(result);
        }

        /// <summary>
        /// 刪除會員(軟刪除)
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<ActionResult<ApiResponseDto<bool>>> DeleteMember(int id)
        {
            var result = await _memberService.DeleteMemberAsync(id);
            
            if (!result.Success)
            {
                return result.ErrorCode switch
                {
                    "MEMBER_NOT_FOUND" => NotFound(result),
                    _ => BadRequest(result)
                };
            }

            return Ok(result);
        }
    }
}