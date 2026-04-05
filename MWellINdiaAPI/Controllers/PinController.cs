using Core.Interfaces.Services;
using Core.Models.Pin;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace MWellIndiaAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PinController : ControllerBase
    {
        private readonly IPinService _pinService;
        public PinController(IPinService pinService)
        {
            _pinService = pinService;
        }

        [HttpPost("CreateProductPin")]
        public async Task<IActionResult> CreateProductPin(CreateProductPinReqModel request)
        {
            try
            {
                var response = await _pinService.CreateProductPin(request);

                if (response.Code == "200")
                    return Ok(response);

                return BadRequest(response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal Server Error: {ex.Message}");
            }
        }
        [HttpPost("UpdateProductPin")]
        public async Task<IActionResult> UpdateProductPin(UpdateProductPinReqModel request)
        {
            try
            {
                var response = await _pinService.UpdateProductPin(request);

                if (response.Code == "200")
                    return Ok(response);

                return BadRequest(response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal Server Error: {ex.Message}");
            }
        }
        [HttpPost("UpdateSalesOrder")]
        public async Task<IActionResult> UpdateSalesOrder(UpdateProductPinReqModel request)
        {
            try
            {
                var response = await _pinService.UpdateSalesOrder(request);

                if (response.Code == "200")
                    return Ok(response);

                return BadRequest(response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal Server Error: {ex.Message}");
            }
        }
        [HttpPost("ProcessOrder")]
        public async Task<IActionResult> ProcessOrder(ProcessOrderReqModel request)
        {
            try
            {
                var response = await _pinService.ProcessOrder(request);

                if (response.Code == "200")
                    return Ok(response);

                return BadRequest(response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal Server Error: {ex.Message}");
            }
        }
        [HttpPost("CancelOrder")]
        public async Task<IActionResult> CancelOrder(CancelOrderReqModel request)
        {
            try
            {
                var response = await _pinService.CancelOrder(request);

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
