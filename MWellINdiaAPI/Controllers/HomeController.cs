using Core.Interfaces.Services;
using Core.Models;
using Microsoft.AspNetCore.Mvc;

namespace MWellIndiaAPI.Controllers
{
    public class HomeController : ControllerBase
    {
        private readonly IHomeService _homeService;
        public HomeController(IHomeService homeService)
        {
            _homeService = homeService;
        }

        [HttpGet("GetCountry")]
        public async Task<IActionResult> GetCountry()
        {
            try
            {
                var response = await _homeService.GetCountry();
                if (response.Code == "200")
                {
                    return Ok(response);
                }
                else
                {
                    return BadRequest(response);
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal Server Error: {ex.Message}");
            }

        }

        [HttpPost("AuthenticateMember")]
        public async Task<IActionResult> AuthenticateMember(AuthenticateReqModel request)
        {
            try
            {
                var response = await _homeService.AuthenticateMember(request);
                if (response.Code == "200")
                {
                    return Ok(response);
                }
                else
                {
                    return BadRequest(response);
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal Server Error: {ex.Message}");
            }
        }

        [HttpPost("ValidateUser")]
        public async Task<IActionResult> ValidateUser(UserProfileReqModel request)
        {
            try
            {
                var response = await _homeService.ValidateUser(request);
                if (response.Code == "200")
                {
                    return Ok(response);
                }
                else
                {
                    return BadRequest(response);
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal Server Error: {ex.Message}");
            }
        }
        [HttpPost("ValidateOTP")]
        public async Task<IActionResult> ValidateOTP(UserProfileReqModel request)
        {
            try
            {
                var response = await _homeService.ValidateOTP(request);
                if (response.Code == "200")
                {
                    return Ok(response);
                }
                else
                {
                    return BadRequest(response);
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal Server Error: {ex.Message}");
            }
        }

        [HttpGet("ValidateSponsor")]
        public async Task<IActionResult> ValidateSponsor(string sponsorId)
        {
            try
            {
                var response = await _homeService.ValidateSponsor(sponsorId);
                if (response.Code == "200")
                {
                    return Ok(response);
                }
                else
                {
                    return BadRequest(response);
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal Server Error: {ex.Message}");
            }
        }

        [HttpPost("TempMemberRegistration")]
        public async Task<IActionResult> TempMemberRegistration(TempMemberRegistrationReqModel request)
        {
            try
            {
                var response = await _homeService.TempMemberRegistration(request);
                if (response.Code == "200")
                {
                    return Ok(response);
                }
                else
                {
                    return BadRequest(response);
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal Server Error: {ex.Message}");
            }
        }

        [HttpPost("RequestFund")]
        public async Task<IActionResult> RequestFund(RequestFundReqModel request)
        {
            try
            {
                var response = await _homeService.RequestFund(request);
                if (response.Code == "200")
                {
                    return Ok(response);
                }
                else
                {
                    return BadRequest(response);
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal Server Error: {ex.Message}");
            }
        }

        [HttpPost("ApprovedRequestFund")]
        public async Task<IActionResult> ApprovedRequestFund(ApproveRequestFundReqModel request)
        {
            try
            {
                var response = await _homeService.ApprovedRequestFund(request);
                if (response.Code == "200")
                {
                    return Ok(response);
                }
                else
                {
                    return BadRequest(response);
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal Server Error: {ex.Message}");
            }
        }

        [HttpPost("ApprovedAndRejectKyc")]
        public async Task<IActionResult> ApprovedAndRejectKyc(ApprovedAndRejectKycReqModel request)
        {
            try
            {
                var response = await _homeService.ApprovedAndRejectedKyc(request);
                if (response.Code == "200")
                {
                    return Ok(response);
                }
                else
                {
                    return BadRequest(response);
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal Server Error: {ex.Message}");
            }
        }
        [HttpPost("SendSmsForVerify")]
        public async Task<IActionResult> SendSmsForVerify(SendSmsForverifyReqModel request)
        {
            try
            {
                var response = await _homeService.SendSmsForVerify(request);
                if (response.Code == "200")
                {
                    return Ok(response);
                }
                else
                {
                    return BadRequest(response);
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal Server Error: {ex.Message}");
            }
        }

        [HttpPost("SubmitRedressalCell")]
        public async Task<IActionResult> SubmitRedressalCell(GrievanceRedressalCellReqModel request)
        {
            try
            {
                var response = await _homeService.SubmitRedressalCell(request);
                if (response.Code == "200")
                {
                    return Ok(response);
                }
                else
                {
                    return BadRequest(response);
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal Server Error: {ex.Message}");
            }
        }

        [HttpPost("ContactUs")]
        public async Task<IActionResult> ContactUs(ContactUsReqModel request)
        {
            try
            {
                var response = await _homeService.ContactUs(request);
                if (response.Code == "200")
                {
                    return Ok(response);
                }
                else
                {
                    return BadRequest(response);
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal Server Error: {ex.Message}");
            }
        }

        [HttpPost("UploadFile")]
        public async Task<IActionResult> UploadFile(IFormFile file)
        {
            try
            {
                var response = await _homeService.UploadFileAsync(file);
                if (response.Code == "200")
                {
                    return Ok(response);
                }
                else
                {
                    return BadRequest(response);
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal Server Error: {ex.Message}");
            }
        }

        [HttpPost("UploadDocument")]
        public async Task<IActionResult> UploadDocumentAsync([FromForm] List<IFormFile> files, [FromForm] string folderName,string fileExtension, [FromForm] int fileSIzeMB)
        {
            try
            {
                var response=await _homeService.UploadDocumentAsync(files,folderName,fileExtension,fileSIzeMB);
                if (response.Code == "200")
                {
                    return Ok(response);
                }
                return BadRequest(response);

            }catch(Exception ex)
            {
                return StatusCode(500, $"Internal Server Error: {ex.Message}");
            }
        }
        [HttpPost("UploadUserImages")]
        public async Task<IActionResult> UploadUserImages([FromForm] List<IFormFile> files, [FromForm] string folderName)
        {
            try
            {
                var response = await _homeService.UploadUserImageAsync(files, folderName);
                if (response.Code == "200")
                {
                    return Ok(response);
                }
                return BadRequest(response);

            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal Server Error: {ex.Message}");
            }
        }
 
    }

}