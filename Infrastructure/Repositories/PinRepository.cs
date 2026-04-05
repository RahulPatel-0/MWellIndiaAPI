using Core.Interfaces.Repositories;
using Core.Models.Pin;
using Dapper;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Repositories
{
    public class PinRepository:IPinRepository
    {
        private readonly IDapperRepository _dapperRepository;
        public PinRepository(IDapperRepository dapperRepository)
        {
            _dapperRepository = dapperRepository;
        }

        public async Task<List<CreateProductPinData>> CreateProductPin(CreateProductPinReqModel request)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@PinDate", request.PinDate);
            parameters.Add("@EmployeeId", request.EmployeeId);
            parameters.Add("@PinData", request.PinData);
            parameters.Add("@Discount", request.Discount);
            parameters.Add("@PaymentAmount", request.PaymentAmount);
            parameters.Add("@OrderAmount", request.OrderAmount);
            parameters.Add("@ShippingAddressId", request.ShippingAddressId);
            parameters.Add("@AllotedMemberId", request.AllotedMemberId);
            parameters.Add("@PaymentModeId", request.PaymentModeId);
            parameters.Add("@PaymentRefNo", request.PaymentRefNo);
            parameters.Add("@Remarks", request.Remarks);

            var result = await _dapperRepository.QueryAsync<CreateProductPinData>("USP_CreateProductEPIN", parameters);

            return result.ToList();
        }
        public async Task<List<UpdateProductPinData>> UpdateProductPin(UpdateProductPinReqModel request)
        {
            return await UpdateOrderCommon(request, "USP_EditEPINOrder");
        }

        public async Task<List<UpdateProductPinData>> UpdateSalesOrder(UpdateProductPinReqModel request)
        {
            return await UpdateOrderCommon(request, "USP_EditNewSalesOrder");
        }

        private async Task<List<UpdateProductPinData>> UpdateOrderCommon(UpdateProductPinReqModel request, string spName)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@OrderId", request.OrderId);
            parameters.Add("@PinDate", request.PinDate);
            parameters.Add("@EmployeeId", request.EmployeeId);
            parameters.Add("@PinData", request.PinData);
            parameters.Add("@Discount", request.Discount);
            parameters.Add("@PaymentAmount", request.PaymentAmount);
            parameters.Add("@OrderAmount", request.OrderAmount);
            parameters.Add("@ShippingAddressId", request.ShippingAddressId);
            parameters.Add("@AllotedMemberId", request.AllotedMemberId);
            parameters.Add("@PaymentModeId", request.PaymentModeId);
            parameters.Add("@PaymentRefNo", request.PaymentRefNo);
            parameters.Add("@Remarks", request.Remarks);
            parameters.Add("@ActionMode", "UpdateEPINOrder");

            var result = await _dapperRepository
                .QueryAsync<UpdateProductPinData>(spName, parameters);

            return result.ToList();
        }
        public async Task<List<ProcessOrderData>> ProcessOrder(ProcessOrderReqModel request)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@orderId", request.OrderId);
            parameters.Add("@ProcessedReamrks", request.ProcessedRemarks);
            parameters.Add("@ProcessedBy", request.ProcessedBy);

            var result = await _dapperRepository
                .QueryAsync<ProcessOrderData>("USP_ProcessEPINOrder", parameters);

            return result.ToList();
        }
        public async Task<List<CancelOrderData>> CancelOrder(CancelOrderReqModel request)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@orderId", request.OrderId);
            parameters.Add("@CancelRemark", request.CancelRemark);
            parameters.Add("@CancelledBy", request.CancelledBy);

            var result = await _dapperRepository
                .QueryAsync<CancelOrderData>("USP_CancelEPINOrder", parameters);

            return result.ToList();
        }
    }
}
