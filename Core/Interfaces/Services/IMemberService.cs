using Core.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace Core.Interfaces.Services
{
    public interface IMemberService
    {
        Task<DataTable> AddProductToCart(CartReqModel request);
        Task<DataTable> GetCart(string clientId);
        Task<DataTable> DeleteCartItem(string carId);
        Task<DataTable> UpdateCartItem(string CartId, string quantity);
        Task<DataTable> CreatePINOrder(CartReqModel request);
        Task<bool> GenerateEPINInvoice(InvoiceReqModel request);
        Task<bool> FireAutoRemainder(string clientId);
        Task<bool> FireAccountSuspension(string clientId);
        Task<bool> FireAutoRenewalSuccess(InvoiceReqModel request);
    }
}
