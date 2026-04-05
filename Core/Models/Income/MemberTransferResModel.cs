using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Models.Income
{
    public class MemberTransferResModel:ApiResponse
    {
        public List<MemberTransferData> Data { get; set; }
    }
    public class MemberTransferData
    {
        public string Status { get; set; }
        public string TransactionId { get; set; }
        public decimal FromBalance { get; set; }
        public decimal ToBalance { get; set; }
    }
}
