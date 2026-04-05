using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Models.Income
{
    public class ManualCommissionReqModel
    {
        public int ClientId { get; set; }
        public string Type { get; set; }
        public decimal Amount { get; set; }
        public string Description { get; set; }
        public int EmployeeId { get; set; }
    }
}
