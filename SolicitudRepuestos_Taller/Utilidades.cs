using CapaDatos;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Utilidades
{
    public static class Conversiones
    {
        public static List<Dictionary<string, object>> DataTableToList(DataTable table)
        {
            var list = new List<Dictionary<string, object>>();
            foreach (DataRow row in table.Rows)
            {
                var dict = new Dictionary<string, object>();
                foreach (DataColumn col in table.Columns)
                    dict[col.ColumnName] = row[col] == DBNull.Value ? null : row[col];
                list.Add(dict);
            }
            return list;
        }

        //public static DataTable ConvertToDotNetTable(IRfcTable sapTable)
        //{
        //    DataTable dt = new DataTable();
        //    for (int i = 0; i < sapTable.ElementCount; i++)
        //    {
        //        RfcElementMetadata metadata = sapTable.GetElementMetadata(i);
        //        dt.Columns.Add(metadata.Name, typeof(string));
        //    }

        //    foreach (IRfcStructure row in sapTable)
        //    {
        //        DataRow dr = dt.NewRow();
        //        for (int i = 0; i < sapTable.ElementCount; i++)
        //        {
        //            dr[i] = row.GetString(i);
        //        }
        //        dt.Rows.Add(dr);
        //    }
        //    return dt;
        //}

    }

    public class AuthorizePermisoAttribute : ActionFilterAttribute
    {
        private readonly string _permiso;

        public AuthorizePermisoAttribute(string permiso)
        {
            _permiso = permiso;
        }

        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            var permisos = HttpContext.Current.Session["Permisos"] as List<string>;

            if (permisos == null || !permisos.Contains(_permiso))
            {
                // Redirigir a Acceso Denegado si no tiene permiso
                filterContext.Result = new RedirectToRouteResult(
                    new System.Web.Routing.RouteValueDictionary
                    {
                        { "controller", "Utils" },
                        { "action", "AccesoDenegado" }
                    }
                );
            }

            base.OnActionExecuting(filterContext);
        }
    }
}
