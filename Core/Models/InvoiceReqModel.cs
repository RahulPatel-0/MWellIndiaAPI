using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Models
{
    public class InvoiceReqModel
    {
        public string BillNo { get; set; }
        public string OrderId { get; set; } //Base64 Encrypted
        public string EmailId { get; set; }
    }
}
