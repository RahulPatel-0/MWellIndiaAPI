using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Models.Order
{
    public class GetCustomerAddressResModel
    {
        public string Code { get; set; }
        public string Message { get; set; }
        public string UserMessage { get; set; }

        public List<GetCustomerAddressData> Data { get; set; }
    }

    public class GetCustomerAddressData
    {
        public string BillingAddress { get; set; }
        public string ShippingAddress { get; set; }
        public string BillingAddressId { get; set; }
        public string ShippingAddressId { get; set; }
    }
}
