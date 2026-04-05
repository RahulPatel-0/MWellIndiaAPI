using Core.Models.Income;
using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Interfaces.Repositories
{
    public interface IIncomeRepository
    {
        Task<List<PreviewIncomeData>> PreviewIncome(PreviewIncomeReqModel request);
        Task<List<ProcessIncomeData>> ProcessIncome(ProcessIncomeReqModel request);
        Task<List<ChangeSponsorIncomeData>> ChangeSponsorRegenrateIncome(ChangeSponsorIncomeReqModel request);
        Task<List<ManualCommissionData>>PostManualCommision(ManualCommissionReqModel request);
        Task<List<MemberTransferData>> MemberToMemberTransfer(MemberTransferReqModel request);
        Task<List<WithdrawData>> SearchWithdrawRequest(SearchWithdrawReqModel request);
        Task<List<ApproveRejectWithdrawData>> ApproveRejectWithdraw(ApproveRejectWithdrawReqModel request);

    }
}
