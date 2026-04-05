using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Models.Income
{
    public class ProcessIncomeReqModel
    {
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
        public string CompensationIds { get; set; }
        public string ProcessedBy { get; set; }
        public string ExcludeUsername { get; set; }
    }
}
