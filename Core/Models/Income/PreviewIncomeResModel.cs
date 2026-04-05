using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Models.Income
{
    public class PreviewIncomeResModel:ApiResponse
    {
        public List<PreviewIncomeData> Data { get; set; }
    }
    public class PreviewIncomeData
    {
        public string UserName { get; set; }
        public decimal Amount { get; set; }
        public string CompensationType { get; set; }
    }
}
