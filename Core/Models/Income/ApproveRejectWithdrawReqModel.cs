using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Models.Income
{
    public class ApproveRejectWithdrawReqModel
    {
        public int WithdrawId { get; set; }
        public int TransactionModeId { get; set; }
        public string TransactionNo { get; set; }
        public string Remarks { get; set; }
        public string Status { get; set; } // Approved / Rejected
        public int EmployeeId { get; set; }
    }
}
