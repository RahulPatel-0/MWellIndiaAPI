using Core.Models.Pin;
using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Interfaces.Services
{
    public interface IPinService
    {
        Task<CreateProductPinResModel> CreateProductPin(CreateProductPinReqModel request);
        Task<UpdateProductPinResModel> UpdateProductPin(UpdateProductPinReqModel request);
        Task<UpdateProductPinResModel> UpdateSalesOrder(UpdateProductPinReqModel request);
        Task<ProcessOrderResModel> ProcessOrder(ProcessOrderReqModel request);
        Task<CancelOrderResModel> CancelOrder(CancelOrderReqModel request);
    }
}
