using Core.Interfaces.Repositories;
using Core.Interfaces.Services;
using Core.Models.Income;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Services
{
    public class IncomeService:IIncomeService
    {
        private readonly IIncomeRepository _incomeRepository;
        public IncomeService(IIncomeRepository incomeRepository)
        {
            _incomeRepository = incomeRepository;
        }
        public async Task<PreviewIncomeResModel> GetIncome(PreviewIncomeReqModel request)
        {
            PreviewIncomeResModel response = new PreviewIncomeResModel();
            var result = await _incomeRepository.PreviewIncome(request);
            if(result==null || !result.Any())
            {
                response.Code = "400";
                response.Message = "No data found";
                return response;
            }
            response.Code = "200";
            response.Message = "Income Preview fetched successfully";
            response.Data = result;
            return response;

        }  
        public async Task<ProcessIncomeResModel> ProcessIncome(ProcessIncomeReqModel request)
        {
            ProcessIncomeResModel response=new ProcessIncomeResModel();
            var result = await _incomeRepository.ProcessIncome(request);
            if(!result.Any() || result == null)
            {
                response.Code = "400";
                response.Message = "Processing failed";
                return response;
            }
            response.Code = "200";
            response.Message = "Income processed Succesfully";
            response.Data=result;
            return response;
        }
        public async Task<ChangeSponsorIncomeResModel> ChangeSponsorRegenrateIncome(ChangeSponsorIncomeReqModel request)
        {
            ChangeSponsorIncomeResModel response=new ChangeSponsorIncomeResModel();
            var result = await _incomeRepository.ChangeSponsorRegenrateIncome(request);
            if(result==null || !result.Any())
            {
                response.Code = "400";
                response.Message = "Regeneration failed.";
                return response;
            }
            response.Code = "200";
            response.Message = "Income regenerated Successfully";
            response.Data=result;
            return response;
        }
        public async Task<ManualCommissionResModel> PostManualCommission(ManualCommissionReqModel request)
        {
            ManualCommissionResModel response=new ManualCommissionResModel();
            if (request.Amount <= 0)
            {
                response.Code = "400";
                response.Message = "Invalid amount";
                return response ;
            }
            var result = await _incomeRepository.PostManualCommision(request);
            if(result==null || !result.Any())
            {
                response.Code = "400";
                response.Message = "Transaction Failed";
                return response;
            }
            response.Code = "200";
            response.Message = "Commission posted successfully";
            response.Data = result;
            return response;
        }
        public async Task<MemberTransferResModel> MemberToMemberTransfer(MemberTransferReqModel request)
        {
            MemberTransferResModel response = new MemberTransferResModel();

            
            if (request.Amount <= 0)
            {
                response.Code = "400";
                response.Message = "Invalid amount.";
                return response;
            }

            if (request.FromClientId == request.ToClientId)
            {
                response.Code = "400";
                response.Message = "Invalid transfer.";
                
                return response;
            }

            var result = await _incomeRepository.MemberToMemberTransfer(request);

            if (result == null || !result.Any())
            {
                response.Code = "400";
                response.Message = "Transfer failed.";
                
                return response;
            }

            response.Code = "200";
            response.Message = "Transfer successful.";
           
            response.Data = result;

            return response;
        }
        public async Task<SearchWithdrawResModel> SearchWithdrawRequest(SearchWithdrawReqModel request)
        {
            SearchWithdrawResModel response = new SearchWithdrawResModel();

            var result = await _incomeRepository.SearchWithdrawRequest(request);

            if (result == null || !result.Any())
            {
                response.Code = "400";
                response.Message = "No records found.";
                
                return response;
            }

            response.Code = "200";
            response.Message = "Success";
          
            response.Data = result;

            return response;
        }
        public async Task<ApproveRejectWithdrawResModel> ApproveRejectWithdraw(ApproveRejectWithdrawReqModel request)
        {
            ApproveRejectWithdrawResModel response = new ApproveRejectWithdrawResModel();

            if (request.WithdrawId <= 0)
            {
                response.Code = "400";
                response.Message = "Invalid withdraw request.";

                return response;
            }

            if (string.IsNullOrEmpty(request.Status))
            {
                response.Code = "400";
                response.Message = "Status required.";

                return response;
            }

            if (request.Status != "Approved" && request.Status != "Rejected")
            {
                response.Code = "400";
                response.Message = "Invalid status.";
               
                return response;
            }

            // Optional: If Approved → TransactionNo required
            if (request.Status == "Approved" && string.IsNullOrEmpty(request.TransactionNo))
            {
                response.Code = "400";
                response.Message = "Transaction number required.";
                
                return response;
            }

            var result = await _incomeRepository.ApproveRejectWithdraw(request);

            if (result == null || !result.Any())
            {
                response.Code = "400";
                response.Message = "Operation failed.";
                
                return response;
            }

            response.Code = "200";
            response.Message = $"Withdraw request {request.Status.ToLower()} successfully.";
           
            response.Data = result;

            return response;
        }
    }
}
