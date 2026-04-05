using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Models
{
    public class SendSmsForverifyReqModel
    {
        public int MemberId { get; set; }
        public string KYCDocumentId { get; set; }
        public string KYCDocumentNo { get; set; }
        public string KYCDocumentPath { get; set; }
        public string ActionMode { get; set; }
    }
}
