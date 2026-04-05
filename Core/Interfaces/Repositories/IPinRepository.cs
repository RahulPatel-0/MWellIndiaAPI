using Core.Models.Pin;
using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Interfaces.Repositories
{
    public interface IPinRepository
    {
        Task<List<CreateProductPinData>> CreateProductPin(CreateProductPinReqModel request);
        Task<List<UpdateProductPinData>> UpdateProductPin(UpdateProductPinReqModel request);
        Task<List<UpdateProductPinData>> UpdateSalesOrder(UpdateProductPinReqModel request);
        Task<List<ProcessOrderData>> ProcessOrder(ProcessOrderReqModel request);
        Task<List<CancelOrderData>> CancelOrder(CancelOrderReqModel request);
    }
}
