using Core.Models.Order;
using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Interfaces.Repositories
{
    public interface IOrderRepository
    {
        Task<List<AutoCompleteCustomerData>> AutoCompleteCustomer(AutoCompleteCustomerReqModel request);
        Task<List<AutoCompleteCustomerData>> AutoCompleteCustomerByType(AutoCompleteCustomerByTypeReqModel request);
        Task<List<AutoCompleteProductData>> AutoCompleteProduct(AutoCompleteProductReqModel request);
        Task<List<GetCustomerAddressData>> GetCustomerAddress(GetCustomerAddressReqModel request);
        Task<List<PlaceOrderData>> PlaceOrder(PlaceOrderReqModel request);
        Task<List<ProcessOrderData>> ProcessOrder(ProcessOrderReqModel request);
        Task<List<CancelOrderData>> CancelOrder(CancelOrderReqModel request);
        string GenerateInvoiceFileName(string orderNumber, string orderId);
        Task<string> GetOrderEmailBody(string orderId);
        Task<string> GetEmployeeEmailBody(string employeeId);
    }
}
