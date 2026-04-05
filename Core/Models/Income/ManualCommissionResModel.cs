using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Models.Income
{
    public class ManualCommissionResModel:ApiResponse
    {
        public List<ManualCommissionData> Data { get; set; }
    }
    public class ManualCommissionData
    {
        public string Status { get; set; }
        public string TransactionId { get; set; }
        public decimal UpdatedBalance { get; set; }
    }
}
