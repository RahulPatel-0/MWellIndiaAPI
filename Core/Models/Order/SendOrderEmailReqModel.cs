using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Models.Order
{
    public class SendOrderEmailReqModel
    {

        public string OrderId { get; set; }
        public string OrderNumber { get; set; }
        public string EmailId { get; set; }
    }
}
