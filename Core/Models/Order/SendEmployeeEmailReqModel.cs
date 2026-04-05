using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Models.Order
{
    public class SendEmployeeEmailReqModel
    {
        public string EmployeeId { get; set; }
        public string EmailId { get; set; }
    }
}
