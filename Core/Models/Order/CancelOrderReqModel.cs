using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Models.Order
{
    public class CancelOrderReqModel
    {
        public int OrderId { get; set; }
        public string CancelRemark { get; set; }
        public int CancelledBy { get; set; }
    }
}
