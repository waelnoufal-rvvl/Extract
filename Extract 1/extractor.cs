using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Extract_1
{
    class extractor
    {
        public class ExtractHeader
        {
            public string ContractorCode { get; set; }
            public string ContractorName { get; set; }
            public string WorkType { get; set; }
            public DateTime ContractDate { get; set; }
            public string ContractCode { get; set; }
            public double ContractValue { get; set; }
            public DateTime PeriodFrom { get; set; }
            public DateTime PeriodTo { get; set; }
            public string ContractType { get; set; }
            public string Sector { get; set; }
            public string ExtractType { get; set; }
            public string ProjectName { get; set; }
            public int QuotationNum { get; set; }
            public int ProjectNo { get; set; }
            public string Region { get; set; }
            public string UnitNum { get; set; }

            public List<ExtractLine> Lines { get; set; } = new List<ExtractLine>();
        }

        public class ExtractLine
        {
            public string ContractCode { get; set; }
            public string ItemCode { get; set; }
            public string Description { get; set; }
            public double Quantity { get; set; }
            public double Price { get; set; }
            public double LineTotal { get; set; }
        }

    }
}
