using System.Web;
using System.Web.Mvc;

namespace LTWeb_Tuan05_Bai3
{
    public class FilterConfig
    {
        public static void RegisterGlobalFilters(GlobalFilterCollection filters)
        {
            filters.Add(new HandleErrorAttribute());
        }
    }
}
