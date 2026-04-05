using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Models.Order
{
    public class CancelOrderResModel
    {
        public string Code { get; set; }
        public string Message { get; set; }
        public string UserMessage { get; set; }

        public List<CancelOrderData> Data { get; set; }
    }

    public class CancelOrderData
    {
        public string Status { get; set; }
        public string OrderId { get; set; }
        public string Remarks { get; set; }
    }
}
