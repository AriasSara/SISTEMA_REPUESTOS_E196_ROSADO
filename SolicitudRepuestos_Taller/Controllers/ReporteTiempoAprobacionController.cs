using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace SolicitudRepuestos_Taller.Controllers
{
    public class ReporteTiempoAprobacionController : Controller
    {
        [HttpGet]
        public ActionResult Vista()
        {
            var co = Session["Co"]?.ToString(); // opcional filtrar por CO

            return View("~/Views/Reportes/ReporteConsolidado.cshtml");
        }
    }
}