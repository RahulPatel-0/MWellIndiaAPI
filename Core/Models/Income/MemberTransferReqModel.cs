using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Models.Income
{
    public class MemberTransferReqModel
    {
        public int FromClientId { get; set; }
        public int ToClientId { get; set; }
        public decimal Amount { get; set; } 
        public string Description { get; set; }
        public int EmployeeId { get; set; }

    }
}
