using Core.Interfaces.Repositories;
using Core.Models.Income;
using Dapper;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Repositories
{
    public class IncomeRepository : IIncomeRepository
    {
        private readonly IDapperRepository _dapperRepository;
        public IncomeRepository(IDapperRepository dapperRepository)
        {
            _dapperRepository = dapperRepository;
        }
        public async Task<List<PreviewIncomeData>> PreviewIncome(PreviewIncomeReqModel request)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("@FromDate", request.FromDate);
            parameters.Add("@ToDate", request.ToDate);
            parameters.Add("@Compensastions", request.CompensastionIds);
            parameters.Add("@ActionMode", "PreviewIncome");
            var result = await _dapperRepository.QueryAsync<PreviewIncomeData>("USP__PreviewCompensation", parameters);
            return result.ToList();
        }
        public async Task<List<ProcessIncomeData>> ProcessIncome(ProcessIncomeReqModel request)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("@FromDate", request.FromDate);
            parameters.Add("@ToDate", request.ToDate);
            parameters.Add("@ProcessedBy", request.ProcessedBy);
            parameters.Add("@CompensationIds", request.CompensationIds);
            parameters.Add("@ExcludeUsername", request.ExcludeUsername);
            var result = await _dapperRepository.QueryAsync<ProcessIncomeData>("USP__PreviewCompensation", parameters);
            return result.ToList();

        }
        public async Task<List<ChangeSponsorIncomeData>> ChangeSponsorRegenrateIncome(ChangeSponsorIncomeReqModel request)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("@ClientId", request.ClientId);
            parameters.Add("@NewSponsorId", request.NewSponsorId);
            var result = await _dapperRepository.QueryAsync<ChangeSponsorIncomeData>("USP_ChangeSponsorRegenerateIncome", parameters);
           return result.ToList() ;
        }
        public async Task<List<ManualCommissionData>> PostManualCommision(ManualCommissionReqModel request)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("@ClientId",request.ClientId);
            parameters.Add("@Type", request.Type);
            parameters.Add("@Amount", request.Amount);
            parameters.Add("@Description", request.Description);
            parameters.Add("@ByEmployeeId", request.EmployeeId);
            var result = await _dapperRepository.QueryAsync<ManualCommissionData>("USP_ManualCommissionPosting", parameters);
            return result.ToList();
        }
        public async Task<List<MemberTransferData>> MemberToMemberTransfer(MemberTransferReqModel request)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("@FromClientId", request.FromClientId);
            parameters.Add("@ToClientId", request.ToClientId);
            parameters.Add("@Amount", request.Amount);
            parameters.Add("@Description", request.Description);
            parameters.Add("@ByEmployeeId", request.EmployeeId);
            var result = await _dapperRepository.QueryAsync<MemberTransferData>("USP_MemberToMemberTransfer", parameters);
            return result.ToList();
        }
        public async Task<List<WithdrawData>> SearchWithdrawRequest(SearchWithdrawReqModel request)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@FromDate", request.FromDate);
            parameters.Add("@ToDate", request.ToDate);
            parameters.Add("@SearchBy", request.SearchBy);
            parameters.Add("@Value", request.Value);
            parameters.Add("@pageindex", request.PageIndex);
            parameters.Add("@Status", request.Status);
            parameters.Add("@ActionMode", request.ActionMode);

            var result = await _dapperRepository
                .QueryAsync<WithdrawData>("USP_ApproveRejectWithdrawRequests", parameters);

            return result.ToList();
        }
    }
}
