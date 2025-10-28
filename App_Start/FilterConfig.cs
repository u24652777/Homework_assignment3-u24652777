using System.Web;
using System.Web.Mvc;

namespace Homework_assignment3_u24652777
{
    public class FilterConfig
    {
        public static void RegisterGlobalFilters(GlobalFilterCollection filters)
        {
            filters.Add(new HandleErrorAttribute());
        }
    }
}
