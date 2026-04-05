using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Models
{
    public class ApprovedAndRejectKycReqModel
    {
        public int id { get; set; }
        public string Status { get; set; }
        public string Description { get; set; }
        public string IpAddress { get; set; }
        public string TakeActionBy { get; set; }
        public string ActionMode { get; set; }

    }
}
