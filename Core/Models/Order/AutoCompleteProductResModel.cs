using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Models.Order
{
    public class AutoCompleteProductResModel
    {
        public string Code { get; set; }
        public string Message { get; set; }
        public string UserMessage { get; set; }

        public List<AutoCompleteProductData> Data { get; set; }
    }

    public class AutoCompleteProductData
    {
        public string ProductId { get; set; }
        public string ProductName { get; set; }
        public string SKU { get; set; }
        public decimal Price { get; set; }
    }
}
