using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Models
{
    public class RequestFundReqModel
    {
        public int MemberId { get; set; }
        public float RequestAmount { get; set; }
        public string Reciept { get; set; }
        public string PaymentMode { get; set; }
        public string TransactionNo { get; set; }
        public string Description { get; set; }
        public string DepositDate { get; set; }
        public string DDDate { get; set; }
        public string RequestedDate { get; set; }
        public string BankId { get; set; }
        public string ActionMode { get; set; }
        public string IPAddress { get; set; }
    }
}
