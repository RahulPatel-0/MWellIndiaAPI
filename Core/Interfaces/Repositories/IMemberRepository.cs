using Core.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace Core.Interfaces.Repositories
{
    public interface IMemberRepository
    {
        Task<DataTable> AddProductToCart(CartReqModel request);
        Task<DataTable> GetCart(string clientId);
        Task<DataTable> DeleteCartItem(string carId);
        Task<DataTable> UpdateCartItem(string CartId, string quantity);
        Task<DataTable> CreatePINOrder(CartReqModel request);
        Task<string> GetOrderProductDetails(string orderId, string billNo);
        Task<DataTable> GetInvoiceData(string orderId);
        Task<DataTable> GetAutoReminderData(string clientId);
        Task<DataTable> GetAccountSuspensionData(string clientId);
        Task<DataTable> GetRenewalData(string orderId);
        Task<string> GetRenewalEmailData(string orderId);
    }
}
