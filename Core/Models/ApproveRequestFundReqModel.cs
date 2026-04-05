using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Models
{
    public class ApproveRequestFundReqModel
    {
        public int RequestId { get; set; }
        public string ApproveAction { get; set; }
        public string AdminDescription { get; set; }
        public string ApprovedBy { get; set; }
        public string AdminIPAddress { get; set; }

        public string ActionMode { get; set; }
    }
}
