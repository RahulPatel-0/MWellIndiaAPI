using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Models.Income
{
    public class SearchWithdrawResModel:ApiResponse
    {
        public List<WithdrawData> Data { get; set; }
    }
    public class WithdrawData
    {
        public int WithdrawId { get; set; }
        public int ClientId { get; set; }
        public decimal Amount { get; set; }
        public string Status { get; set; }
        public DateTime RequestDate { get; set; }
    }
}
