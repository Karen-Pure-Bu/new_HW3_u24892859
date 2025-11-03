using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace new_HW3_u24892859.ViewModels
{
    public class ProductReportViewModel
    {
       
        
            public string ProductName { get; set; }
            public string BrandName { get; set; }
            public string CategoryName { get; set; }
            public int ModelYear { get; set; }
            public decimal ListPrice { get; set; }

        // New property for bonus marks
        public string Description { get; set; }

    }
}