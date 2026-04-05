using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Models
{
    public class ContactUsReqModel
    {
        public string Name { get; set; }
        public string PostalCode { get; set; }
        public string State { get; set; }
        public string City { get; set; }
        public string Mobile { get; set; }
        public string Email { get; set; }
        public string QueryType { get; set; }
        public string Message { get; set; }
    }
}
