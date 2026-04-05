using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Models.Order
{
    public class ProcessOrderResModel
    {
        public string Code { get; set; }
        public string Message { get; set; }
        public string UserMessage { get; set; }

        public List<ProcessOrderData> Data { get; set; }
    }

    public class ProcessOrderData
    {
        public string Status { get; set; }
        public string OrderId { get; set; }
        public string Remarks { get; set; }
    }
}
