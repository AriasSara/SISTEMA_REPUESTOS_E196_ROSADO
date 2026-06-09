using CapaDatos;
using SolicitudRepuestos_Taller.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using static SolicitudRepuestos_Taller.Controllers.PedidosController;

namespace SolicitudRepuestos_Taller.Controllers
{
    public class HomeController : Controller
    {

        private string GetCO()
        {
            var co = (Session["CentroLogistico_OPE"] ?? "").ToString();
            return string.IsNullOrWhiteSpace(co) ? "N/A" : co;
        }

        private bool EsOperativo()
        {
            var co = GetCO();
            return !co.Equals("N/A", StringComparison.OrdinalIgnoreCase);
        }

        // Ajusta esto a tu lógica real de admin.
        // Aquí: si NO es operativo, lo tratamos como admin (ej: usuarios de central).
        private bool EsAdmin()
        {
            return !EsOperativo();
        }

        public ActionResult Vista(string CO)
        {
            ViewBag.EsOperativo = EsOperativo();
            ViewBag.EsAdmin = EsAdmin();

            if (string.IsNullOrEmpty(CO))
            {
                CO = Session["CO"]?.ToString();
            }
            var servicio = new SolicitudPedidosService();

            // trae la lista desde BD (te muestro abajo cómo mapear)
            var lista = servicio.ObtenerEstadoPedidos();
            //lista = servicio.GetSupervisores(CO);

            return View("~/Views/Principal/Home.cshtml", lista);
        }

        public class SolicitudPedidosService
        {
            //ENCAZEBADO DE LA SOLICITUD
            public List<DashItemEstado> ObtenerEstadoPedidos()
            {

                DataTable dt = CapaDatos.Datos.SPObtenerDataTable("SP_GetDashboardEstados");

                var lista = new List<DashItemEstado>();
                if (dt == null || dt.Rows.Count == 0) 
                    return lista;

                foreach (DataRow row in dt.Rows)
                {
                    lista.Add(new DashItemEstado
                    {
                        Label = row[0].ToString(), 
                        Total = Convert.ToInt32(row[1])  
                    });
                }

                return lista;

            }

            public List<DashSupervisores> GetSupervisores(string CO)
            {
                var parametros = new List<Parametros>
                {
                    new Parametros("@CO", CO, SqlDbType.VarChar)
                };
                DataTable dt = CapaDatos.Datos.SPObtenerDataTable("SP_GetSupervisores", parametros);

                var supervisores = new List<DashSupervisores>();

                if (dt == null || dt.Rows.Count == 0)
                    return supervisores;

                foreach (DataRow row in dt.Rows)
                {
                    supervisores.Add(new DashSupervisores
                    {
                        Nombre = row[0].ToString(), // o row["Codigo"]
                        Total = Convert.ToInt32(row[1])  // o row["Nombre"]
                    });
                }

                return supervisores;
            }
        }


    }
}