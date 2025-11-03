using System.Web;
using System.Web.Mvc;

namespace new_HW3_u24892859
{
    public class FilterConfig
    {
        public static void RegisterGlobalFilters(GlobalFilterCollection filters)
        {
            filters.Add(new HandleErrorAttribute());
        }
    }
}
