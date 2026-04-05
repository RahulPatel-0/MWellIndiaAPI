using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Models.Income
{
    public class SearchWithdrawReqModel
    {
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public string SearchBy { get; set; }
        public string Value { get; set; }
        public int PageIndex { get; set; }
        public string Status { get; set; }
        public string ActionMode { get; set; } = "Search";
    }
}
