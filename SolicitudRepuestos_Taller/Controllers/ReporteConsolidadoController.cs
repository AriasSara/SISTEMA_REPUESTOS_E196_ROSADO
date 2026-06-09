using CapaDatos;
using DevExpress.Web.Mvc;
using SolicitudRepuestos_Taller.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Utilidades;
using static SolicitudRepuestos_Taller.Controllers.PedidosController;

namespace SolicitudRepuestos_Taller.Controllers
{
    public class ReporteConsolidadoController : Controller
    {
        [HttpGet]
        public ActionResult Vista()
        {
            var co = Session["Co"]?.ToString(); // opcional filtrar por CO
            //var servicio = new SolicitudPedidosService();

            //// trae la lista desde BD (te muestro abajo cómo mapear)
            //var lista = servicio.ObtenerEncPedidos(co);

            return View("~/Views/Reportes/ReporteConsolidado.cshtml");
        }

        [AuthorizePermiso("RRECO")]
        [HttpGet]
        public ActionResult ReporteConsolidado(string centroOpe, string fechaInicio, string fechaFin)
        {
            try
            {
                var COsession = Session["Co"]?.ToString();

                if (!string.IsNullOrWhiteSpace(COsession) && !string.Equals(COsession, "N/A", StringComparison.OrdinalIgnoreCase))
                {
                    centroOpe = COsession;
                }

                string execSP = $@"
                    EXEC [BD\ALIAR].[REPUESTOS_TALLER].[dbo].[SP_Reporte_ConsolidadoSolicitudes] 
                        @FECHAINICIO = '{fechaInicio}',
                        @FECHAFIN = '{fechaFin}',
                        @CO = '{centroOpe}'
                ";

                var tablaResult = Datos.GetDataTable(execSP);

                if (tablaResult != null && tablaResult.Rows.Count > 0)
                {
                    var lista = ConvertirDataTableALista(tablaResult);
                    Session["ReporteConsolidado"] = lista;
                    return Json(new { estado = "OK" }, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    return Json(new { estado = "NOTOK", mensaje = "No se encontraron resultados." }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                return Json(new { estado = "ERROR", mensaje = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }


        private List<ConsolidadoSolicitudes> ConvertirDataTableALista(DataTable tabla)
        {
            var lista = new List<ConsolidadoSolicitudes>();

            foreach (DataRow row in tabla.Rows)
            {
                lista.Add(new ConsolidadoSolicitudes
                {
                    Co = row["CO"].ToString(),
                    DescripcionCO = row["DESCRIPCIONCO"].ToString(),
                    TipoDocumento = row["TIPO_DOCUMENTO"].ToString(),
                    NroDocumento = row["NRO_DOCUMENTO"].ToString(),
                    FechaPedido = row["FECHA_PEDIDO"] == DBNull.Value ? null : (DateTime?)row["FECHA_PEDIDO"],
                    Estado = row["ESTADO"].ToString(),
                    Area = row["AREA_EMPRESA"].ToString(),
                    CodigoMaquina = row["CODIGO_MAQ"].ToString(),
                    DescMaquina = row["DESC_MAQUINA"].ToString(),
                    CodigoSistema = row["CODIGO_SIS"].ToString(),
                    DescSistema = row["DESC_SISTEMA"].ToString(),
                    UsuarioCreacion = row["USUARIO_CREACION"].ToString(),
                    FechaHoraCreacion = row["FECHAHORA_CREACION"] == DBNull.Value ? null : (DateTime?)row["FECHAHORA_CREACION"],
                    UsuarioEdicion = row["USUARIO_MODIFICACION"].ToString(),
                    FechaHoraEdicion = row["FECHAHORA_MODIFICACION"] == DBNull.Value ? null : (DateTime?)row["FECHAHORA_MODIFICACION"],
                    UsuarioEliminacion = row["USUARIO_ELIMINACION"].ToString(),
                    FechaHoraEliminacion = row["FECHAHORA_ELIMINACION"] == DBNull.Value ? null : (DateTime?)row["FECHAHORA_ELIMINACION"],
                    Observaciones = row["OBSERVACIONES"].ToString(),
                    CantidadRep = row["CANT_REPUESTOS"].ToString(),
                    CantidadRepAprobados = row["CANT_REPUESTOS_APROBADOS"].ToString(),
                    CantidadRepEliminados = row["CANT_REPUESTOS_ELIMINADOS"].ToString(),
                    CantidadRepPendApro = row["CANT_REPUESTOS_PENDIENTES_APROBAR"].ToString(),
                    CantidadRepNuevos = row["CANTIDAD_REPUESTOS_NUEVOS"].ToString(),
                    CantidadRepSap = row["CANTIDAD_REPUESTOS_SAP"].ToString()

                });
            }

            return lista;
        }

    }
}