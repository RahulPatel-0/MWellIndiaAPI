using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Models.Income
{
    public class PreviewIncomeReqModel
    {
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
        public string CompensastionIds { get; set; }
    }
}
