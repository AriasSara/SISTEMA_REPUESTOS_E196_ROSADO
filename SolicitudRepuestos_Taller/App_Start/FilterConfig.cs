using System.Web;
using System.Web.Mvc;

namespace SolicitudRepuestos_Taller
{
    public class FilterConfig
    {
        public static void RegisterGlobalFilters(GlobalFilterCollection filters)
        {
            filters.Add(new HandleErrorAttribute());
        }
    }
}
