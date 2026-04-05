using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Models.Order
{
    public class AutoCompleteCustomerResModel
    {
        public string Code { get; set; }
        public string Message { get; set; }
        public string UserMessage { get; set; }

        public List<AutoCompleteCustomerData> Data { get; set; }
    }

    public class AutoCompleteCustomerData
    {
        public string ClientId { get; set; }
        public string Name { get; set; }
        public string Mobile { get; set; }
        public string Email { get; set; }
    }
}
