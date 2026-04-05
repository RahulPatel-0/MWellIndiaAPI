using Core.Interfaces.Services;
using Core.Models;
using Microsoft.AspNetCore.Mvc;

namespace MWellIndiaAPI.Controllers
{
    public class MemberController : ControllerBase
    {
        private readonly IMemberService _memberService;
        public MemberController(IMemberService memberService)
        {
            _memberService = memberService;
        }

        [HttpPost("AddCart")]
        public async Task<IActionResult> AddProductToCart(CartReqModel request)
        {
            try
            {
                var response = await _memberService.AddProductToCart(request);
                if (response != null)
                {
                    return Ok(response);
                }
                else
                {
                    return BadRequest("Failed to add product to cart.");
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal Server Error: {ex.Message}");
            }

        }
        [HttpPost("FetchCart")]
        public async Task<IActionResult> FetchCart(CartReqModel request)
        {
            try
            {
                var response = await _memberService.GetCart(request.ClientId);
                if (response != null)
                {
                    return Ok(response);
                }
                else
                {
                    return BadRequest("Failed to retrieve cart.");
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal Server Error: {ex.Message}");
            }
        }

        [HttpPost("DeleteCartItem")]
        public async Task<IActionResult> DeleteCartItem(CartReqModel request)
        {
            try
            {
                var response = await _memberService.DeleteCartItem(request.CartId);
                if (response != null)
                {
                    return Ok(response);
                }
                else
                {
                    return BadRequest("Failed to delete cart item.");
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal Server Error: {ex.Message}");
            }


        }

        [HttpPost("UpdateCart")]
        public async Task<IActionResult> UpdateCart(CartReqModel request)
        {
            try
            {
                var response = await _memberService.UpdateCartItem(request.CartId, request.Quantity);
                if (response != null)
                {
                    return Ok(response);
                }
                else
                {
                    return BadRequest("Failed to update cart item.");
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal Server Error: {ex.Message}");
            }
        }

        [HttpPost("PlacePinOrder")]
        public async Task<IActionResult> PlacePINOrder(CartReqModel request)
        {
            try
            {
                //Not completed
                var response = await _memberService.CreatePINOrder(request);
                if (response == null)
                {
                    return BadRequest("Failed to place PIN order.");

                }

                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal Server Error: {ex.Message}");
            }
        }

        [HttpPost("Reminder")]
        public async Task<IActionResult> FireAutoRenewalReminderEmail(WithdrawModel request)
        {
            try
            {
                var response = await _memberService.FireAutoRemainder(request.ClientId);
                if (response)
                {
                    return Ok("Auto renewal reminder email sent successfully.");
                }
                else
                {
                    return BadRequest("Failed to send auto renewal reminder email.");
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal Server Error: {ex.Message}");
            }
        }

        [HttpPost("Suspension")]
        public async Task<IActionResult> FireAccountSuspensionEmail(WithdrawModel request)
        {
            try
            {
                var response = await _memberService.FireAccountSuspension(request.ClientId);
                if (response)
                {
                    return Ok("Account suspension email sent successfully.");
                }
                else
                {
                    return BadRequest("Failed to send account suspension email.");
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal Server Error: {ex.Message}");
            }
        }

        [HttpPost("Success")]
        public async Task<IActionResult> FireAutoRenewalSuccessEmail(InvoiceReqModel request)
        {
            try
            {
                var response = await _memberService.FireAutoRenewalSuccess(request);
                if (response)
                {
                    return Ok("Auto renewal success email sent successfully.");
                }
                else
                {
                    return BadRequest("Failed to send auto renewal success email.");
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal Server Error: {ex.Message}");
            }
        }
     }
}