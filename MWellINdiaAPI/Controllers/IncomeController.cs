using Core.Interfaces.Services;
using Core.Models.Income;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace MWellIndiaAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class IncomeController : ControllerBase
    {
        private readonly IIncomeService _incomeService;
        public IncomeController(IIncomeService incomeService)
        {
            _incomeService = incomeService;
        }
        [HttpPost("PreviewIncome")]
        public async Task<IActionResult> PreviewIncome([FromBody] Core.Models.Income.PreviewIncomeReqModel request)
        {
            try
            {
                var result = await _incomeService.GetIncome(request);
                if (result == null || result.Data == null || !result.Data.Any())
                {
                    return BadRequest(result);
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500,$"Internal Server Error: {ex.Message}");
            }
        }

        [HttpPost("ProcessIncome")]
        public async Task<IActionResult> ProcessIncome(ProcessIncomeReqModel request)
        {
            try
            {
                var response = await _incomeService.ProcessIncome(request);
                if (response.Code == "200")
                {
                    return Ok(response);    
                }
                return BadRequest(response);
            }catch (Exception ex)
            {
                return StatusCode(500, $"Internal Server Error:{ex.Message}");
            }
        }
        [HttpPost("ChangeSponsorIncome")]
        public async Task<IActionResult> ChangeSponsorIncome(ChangeSponsorIncomeReqModel request)
        {
            try
            {
                var response = await _incomeService.ChangeSponsorRegenrateIncome(request);
                if (response.Code == "200")
                {
                    return Ok(response);
                }
                return BadRequest(response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal Server Error:{ex.Message}");
            }
        }

        [HttpPost("ManualCommission")]
        public async Task<IActionResult> PostManualCommission(ManualCommissionReqModel request)
        {
            try
            {
                var response = await _incomeService.PostManualCommission(request);
                if (response.Code == "200")
                {
                    return Ok(response);
                }
                return BadRequest(response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal Server Error:{ex.Message}");
            }
        }
        [HttpPost("MemberTransfer")]
        public async Task<IActionResult> MemberToMemberTransfer(MemberTransferReqModel request)
        {
            try
            {
                var response = await _incomeService.MemberToMemberTransfer(request);

                if (response.Code == "200")
                    return Ok(response);

                return BadRequest(response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal Server Error: {ex.Message}");
            }
        }
        [HttpPost("SearchWithdraw")]
        public async Task<IActionResult> SearchWithdrawRequest(SearchWithdrawReqModel request)
        {
            try
            {
                var response = await _incomeService.SearchWithdrawRequest(request);

                if (response.Code == "200")
                    return Ok(response);

                return BadRequest(response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal Server Error: {ex.Message}");
            }
        }
        [HttpPost("ApproveRejectWithdraw")]
        public async Task<IActionResult> ApproveRejectWithdraw(ApproveRejectWithdrawReqModel request)
        {
            try
            {
                var response = await _incomeService.ApproveRejectWithdraw(request);

                if (response.Code == "200")
                    return Ok(response);

                return BadRequest(response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal Server Error: {ex.Message}");
            }
        }
    }
}
