using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Models.Income
{
    public class ProcessIncomeResModel:ApiResponse
    {
        public List<ProcessIncomeData> Data { get; set; }
    }
    public class ProcessIncomeData
    {
        public string Status { get; set; }
        public string Remarks { get; set; }
        public decimal TotalProcessedAmount { get; set; }
        
    }
}
