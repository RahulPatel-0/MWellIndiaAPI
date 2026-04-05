using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Models.Order
{
    public class PlaceOrderResModel
    {
        public string Code { get; set; }
        public string Message { get; set; }
        public string UserMessage { get; set; }

        public List<PlaceOrderData> Data { get; set; }
    }

    public class PlaceOrderData
    {
        public string Status { get; set; }
        public string OrderId { get; set; }
        public string OrderNumber { get; set; }
    }
}
