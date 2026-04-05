using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Models.Income
{
    public class ChangeSponsorIncomeResModel:ApiResponse
    {
        public List<ChangeSponsorIncomeData> Data {get;set;}
    }
    public class ChangeSponsorIncomeData
    {
        public string Status {get;set;}
        public string Remarks {get;set;}
    }
}
