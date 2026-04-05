using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Models.Income
{
    public class ChangeSponsorIncomeReqModel
    {
        public int ClientId { get; set; }
        public int NewSponsorId { get; set; }
    }
}
