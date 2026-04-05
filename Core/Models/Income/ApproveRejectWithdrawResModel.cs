using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Models.Income
{
    public class ApproveRejectWithdrawResModel:ApiResponse
    {
        public List<ApproveRejectWithdrawData> Data { get; set; }
    }
    public class ApproveRejectWithdrawData
    {
        public string Status { get; set; }
        public string TransactionNo { get; set; }
        public decimal ProcessedAmount { get; set; }
    }
}
