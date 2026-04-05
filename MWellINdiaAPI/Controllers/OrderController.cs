using Core.Interfaces.Services;
using Core.Models.Order;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace MWellIndiaAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderController : ControllerBase
    {
        private readonly IOrderService _orderService;
        public OrderController(IOrderService orderService)
        {
            _orderService = orderService;
        }

        [HttpPost("AutocompleteCustomer")]
        public async Task<IActionResult> AutoCompleteCustomer(AutoCompleteCustomerReqModel request)
        {
            try
            {
                var response = await _orderService.AutoCompleteCustomer(request);

                if (response.Code == "200")
                    return Ok(response);

                return BadRequest(response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal Server Error: {ex.Message}");
            }
        }
        [HttpPost("AutocompleteCustomerByType")]
        public async Task<IActionResult> AutoCompleteCustomerByType(AutoCompleteCustomerByTypeReqModel request)
        {
            try
            {
                var response = await _orderService.AutoCompleteCustomerByType(request);

                if (response.Code == "200")
                    return Ok(response);

                return BadRequest(response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal Server Error: {ex.Message}");
            }
        }
        [HttpPost("AutocompleteProduct")]
        public async Task<IActionResult> AutoCompleteProduct(AutoCompleteProductReqModel request)
        {
            try
            {
                var response = await _orderService.AutoCompleteProduct(request);

                if (response.Code == "200")
                    return Ok(response);

                return BadRequest(response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal Server Error: {ex.Message}");
            }
        }
        [HttpPost("GetCustomerAddress")]
        public async Task<IActionResult> GetCustomerAddress(GetCustomerAddressReqModel request)
        {
            try
            {
                var response = await _orderService.GetCustomerAddress(request);

                if (response.Code == "200")
                    return Ok(response);

                return BadRequest(response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal Server Error: {ex.Message}");
            }
        }
        [HttpPost("PlaceOrder")]
        public async Task<IActionResult> PlaceOrder(PlaceOrderReqModel request)
        {
            try
            {
                var response = await _orderService.PlaceOrder(request);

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
                var response = await _orderService.ProcessOrder(request);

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
                var response = await _orderService.CancelOrder(request);

                if (response.Code == "200")
                    return Ok(response);

                return BadRequest(response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal Server Error: {ex.Message}");
            }
        }
        [HttpPost("SendOrderEmail")]
        public async Task<IActionResult> SendOrderEmail(SendOrderEmailReqModel request)
        {
            try
            {
                var response = await _orderService.SendOrderEmail(request);

                if (response.Code == "200")
                    return Ok(response);

                return BadRequest(response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal Server Error: {ex.Message}");
            }
        }
        [HttpPost("SendEmployeeEmail")]
        public async Task<IActionResult> SendEmployeeEmail(SendEmployeeEmailReqModel request)
        {
            try
            {
                var response = await _orderService.SendEmployeeEmail(request);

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
