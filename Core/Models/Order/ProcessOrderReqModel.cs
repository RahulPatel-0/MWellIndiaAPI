using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Models.Order
{
    public class ProcessOrderReqModel
    {
        public int OrderId { get; set; }
        public string ProcessedRemarks { get; set; }
        public int ProcessedBy { get; set; }
    }
}
