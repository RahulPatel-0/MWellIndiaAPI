using Core.Models.Order;
using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Interfaces.Services
{
    public interface IOrderService
    {
        Task<AutoCompleteCustomerResModel> AutoCompleteCustomer(AutoCompleteCustomerReqModel request);
        Task<AutoCompleteCustomerResModel> AutoCompleteCustomerByType(AutoCompleteCustomerByTypeReqModel request);
        Task<AutoCompleteProductResModel> AutoCompleteProduct(AutoCompleteProductReqModel request);
        Task<GetCustomerAddressResModel> GetCustomerAddress(GetCustomerAddressReqModel request);
        Task<PlaceOrderResModel> PlaceOrder(PlaceOrderReqModel request);
        Task<ProcessOrderResModel> ProcessOrder(ProcessOrderReqModel request);
        Task<CancelOrderResModel> CancelOrder(CancelOrderReqModel request);
        Task<SendOrderEmailResModel> SendOrderEmail(SendOrderEmailReqModel request);
    }
}
