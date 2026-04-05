using Core.Interfaces.Repositories;
using Core.Interfaces.Services;
using Core.Models.Order;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Services
{
    public class OrderService
    {
        private readonly IOrderRepository _orderRepository;
        private readonly ICommonService _commonService;
        public OrderService(IOrderRepository orderRepository, ICommonService commonService)
        {
            _orderRepository = orderRepository;
            _commonService = commonService;
        }

        public async Task<AutoCompleteCustomerResModel> AutoCompleteCustomer(AutoCompleteCustomerReqModel request)
        {
            AutoCompleteCustomerResModel response = new AutoCompleteCustomerResModel();

            var result = await _orderRepository.AutoCompleteCustomer(request);

            if (result == null || !result.Any())
            {
                response.Code = "400";
                response.Message = "No data found.";
                response.UserMessage = "No customer found.";
                return response;
            }

            response.Code = "200";
            response.Message = "Success";
            response.UserMessage = "Customer list fetched successfully.";
            response.Data = result;

            return response;
        }
        public async Task<AutoCompleteCustomerResModel> AutoCompleteCustomerByType(AutoCompleteCustomerByTypeReqModel request)
        {
            AutoCompleteCustomerResModel response = new AutoCompleteCustomerResModel();

            var result = await _orderRepository.AutoCompleteCustomerByType(request);

            if (result == null || !result.Any())
            {
                response.Code = "400";
                response.Message = "No data found.";
                response.UserMessage = "No customer found.";
                return response;
            }

            response.Code = "200";
            response.Message = "Success";
            response.UserMessage = "Customer list fetched successfully.";
            response.Data = result;

            return response;
        }
        public async Task<AutoCompleteProductResModel> AutoCompleteProduct(AutoCompleteProductReqModel request)
        {
            AutoCompleteProductResModel response = new AutoCompleteProductResModel();

            var result = await _orderRepository.AutoCompleteProduct(request);

            if (result == null || !result.Any())
            {
                response.Code = "400";
                response.Message = "No data found.";
                response.UserMessage = "No product found.";
                return response;
            }

            response.Code = "200";
            response.Message = "Success";
            response.UserMessage = "Product list fetched successfully.";
            response.Data = result;

            return response;
        }
        public async Task<GetCustomerAddressResModel> GetCustomerAddress(GetCustomerAddressReqModel request)
        {
            GetCustomerAddressResModel response = new GetCustomerAddressResModel();

            var result = await _orderRepository.GetCustomerAddress(request);

            if (result == null || !result.Any())
            {
                response.Code = "400";
                response.Message = "No data found.";
                response.UserMessage = "No address found for this customer.";
                return response;
            }

            response.Code = "200";
            response.Message = "Success";
            response.UserMessage = "Customer address fetched successfully.";
            response.Data = result;

            return response;
        }
        public async Task<PlaceOrderResModel> PlaceOrder(PlaceOrderReqModel request)
        {
            PlaceOrderResModel response = new PlaceOrderResModel();

            var result = await _orderRepository.PlaceOrder(request);

            if (result == null || !result.Any())
            {
                response.Code = "400";
                response.Message = "Order creation failed.";
                response.UserMessage = "Unable to place order.";
                return response;
            }

            response.Code = "200";
            response.Message = "Success";
            response.UserMessage = "Order placed successfully.";
            response.Data = result;

            return response;
        }
        public async Task<ProcessOrderResModel> ProcessOrder(ProcessOrderReqModel request)
        {
            ProcessOrderResModel response = new ProcessOrderResModel();

            var result = await _orderRepository.ProcessOrder(request);

            if (result == null || !result.Any())
            {
                response.Code = "400";
                response.Message = "Processing failed.";
                response.UserMessage = "Unable to process order.";
                return response;
            }

            response.Code = "200";
            response.Message = "Success";
            response.UserMessage = "Order processed successfully.";
            response.Data = result;

            return response;
        }
        public async Task<CancelOrderResModel> CancelOrder(CancelOrderReqModel request)
        {
            CancelOrderResModel response = new CancelOrderResModel();

            var result = await _orderRepository.CancelOrder(request);

            if (result == null || !result.Any())
            {
                response.Code = "400";
                response.Message = "Cancellation failed.";
                response.UserMessage = "Unable to cancel order.";
                return response;
            }

            response.Code = "200";
            response.Message = "Success";
            response.UserMessage = "Order cancelled successfully.";
            response.Data = result;

            return response;
        }
        public async Task<SendOrderEmailResModel> SendOrderEmail(SendOrderEmailReqModel request)
        {
            SendOrderEmailResModel response = new SendOrderEmailResModel();

            try
            {
                // Step 1: Generate Invoice PDF
                string fileName = _orderRepository.GenerateInvoiceFileName(request.OrderNumber, request.OrderId);

                // Step 2: Get Email Body
                string emailBody = await _orderRepository.GetOrderEmailBody(request.OrderId);

                // Step 3: Build attachment path
                string attachmentPath = Path.Combine(Directory.GetCurrentDirectory(), "Invoice", fileName + ".pdf");

                // Step 4: Send Email
                _commonService.SendEmail(
                    request.EmailId,
                    "Order Confirmation Email",
                    emailBody,
                    attachmentPath
                );

                response.Code = "200";
                response.Message = "Success";
                response.UserMessage = "Order email sent successfully.";
            }
            catch (Exception ex)
            {
                response.Code = "500";
                response.Message = ex.Message;
                response.UserMessage = "Failed to send order email.";
            }

            return response;
        }
        public async Task<SendEmployeeEmailResModel> SendEmployeeEmail(SendEmployeeEmailReqModel request)
        {
            SendEmployeeEmailResModel response = new SendEmployeeEmailResModel();

            try
            {
                string emailBody = await _orderRepository.GetEmployeeEmailBody(request.EmployeeId);

                if (string.IsNullOrEmpty(emailBody))
                {
                    response.Code = "400";
                    response.Message = "No data found.";
                    response.UserMessage = "Employee details not found.";
                    return response;
                }

               
                _commonService.SendEmail(
                    request.EmailId,
                    "Welcome to AMwell India",
                    emailBody
                );

                response.Code = "200";
                response.Message = "Success";
                response.UserMessage = "Email sent successfully.";
            }
            catch (Exception ex)
            {
                response.Code = "500";
                response.Message = ex.Message;
                response.UserMessage = "Failed to send email.";
            }

            return response;
        }
    }
}
