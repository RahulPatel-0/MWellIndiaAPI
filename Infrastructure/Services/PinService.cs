using Core.Interfaces.Repositories;
using Core.Interfaces.Services;
using Core.Models.Pin;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Services
{
    public class PinService:IPinService
    {
        private readonly IPinRepository _pinRepository;
        public PinService(IPinRepository pinRepository)
        {
            _pinRepository = pinRepository;
        }

        public async Task<CreateProductPinResModel> CreateProductPin(CreateProductPinReqModel request)
        {
            CreateProductPinResModel response = new CreateProductPinResModel();

            var result = await _pinRepository.CreateProductPin(request);

            if (result == null || !result.Any())
            {
                response.Code = "400";
                response.Message = "Creation failed.";
                response.UserMessage = "Unable to create PIN order.";
                return response;
            }

            response.Code = "200";
            response.Message = "Success";
            response.UserMessage = "PIN created successfully.";
            response.Data = result;

            return response;
        }
        public async Task<UpdateProductPinResModel> UpdateProductPin(UpdateProductPinReqModel request)
        {
            UpdateProductPinResModel response = new UpdateProductPinResModel();

            var result = await _pinRepository.UpdateProductPin(request);

            if (result == null || !result.Any())
            {
                response.Code = "400";
                response.Message = "Update failed.";
                response.UserMessage = "Unable to update PIN order.";
                return response;
            }

            response.Code = "200";
            response.Message = "Success";
            response.UserMessage = "PIN updated successfully.";
            response.Data = result;

            return response;
        }
        public async Task<UpdateProductPinResModel> UpdateSalesOrder(UpdateProductPinReqModel request)
        {
            UpdateProductPinResModel response = new UpdateProductPinResModel();

            var result = await _pinRepository.UpdateSalesOrder(request);

            if (result == null || !result.Any())
            {
                response.Code = "400";
                response.Message = "Update failed.";
                response.UserMessage = "Unable to update sales order.";
                return response;
            }

            response.Code = "200";
            response.Message = "Success";
            response.UserMessage = "Sales order updated successfully.";
            response.Data = result;

            return response;
        }
        public async Task<ProcessOrderResModel> ProcessOrder(ProcessOrderReqModel request)
        {
            ProcessOrderResModel response = new ProcessOrderResModel();

            var result = await _pinRepository.ProcessOrder(request);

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

            var result = await _pinRepository.CancelOrder(request);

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
    }
}
