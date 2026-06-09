using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace SolicitudRepuestos_Taller.Controllers
{
    public class GridVController : Controller
    {
        [ValidateInput(false)]
        public ActionResult GVP1()
        {
            return PartialView("~/Views/PartialViews/_GVP01.cshtml", Session["ReporteConsolidado"]);
        }

        [ValidateInput(false)]
        public ActionResult GVP2()
        {
            return PartialView("~/Views/PartialViews/_GVP02.cshtml", Session["ReporteDetalleSolicitudes"]);
        }

        [ValidateInput(false)]
        public ActionResult GVP3()
        {
            return PartialView("~/Views/PartialViews/_GVP03.cshtml", Session["ReporteConsumoRepuestosPeriodo"]);
        }

        [ValidateInput(false)]
        public ActionResult GVP4()
        {
            return PartialView("~/Views/PartialViews/_GVP04.cshtml", Session["ReporteTiempoAprobacion"]);
        }
    }
}