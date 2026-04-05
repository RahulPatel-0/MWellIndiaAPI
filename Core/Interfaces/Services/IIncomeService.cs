using Core.Models.Income;
using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Interfaces.Services
{
    public interface IIncomeService
    {
        Task<PreviewIncomeResModel> GetIncome(PreviewIncomeReqModel request);
        Task<ProcessIncomeResModel> ProcessIncome(ProcessIncomeReqModel request);
        Task<ChangeSponsorIncomeResModel> ChangeSponsorRegenrateIncome(ChangeSponsorIncomeReqModel request);
        Task<ManualCommissionResModel> PostManualCommission(ManualCommissionReqModel request);
        Task<MemberTransferResModel> MemberToMemberTransfer(MemberTransferReqModel request);
        Task<SearchWithdrawResModel> SearchWithdrawRequest(SearchWithdrawReqModel request);
        Task<ApproveRejectWithdrawResModel> ApproveRejectWithdraw(ApproveRejectWithdrawReqModel request);
    }
}
