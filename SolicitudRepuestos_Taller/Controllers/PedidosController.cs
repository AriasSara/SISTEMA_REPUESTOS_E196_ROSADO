using CapaDatos;
using SolicitudRepuestos_Taller.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Net.Mime;
using System.Text;
using System.Web;
using System.Web.Mvc;
using System.Web.Services.Description;
using static SolicitudRepuestos_Taller.Controllers.SolicitudRepuestosController;

namespace SolicitudRepuestos_Taller.Controllers
{
    public class PedidosController : Controller
    {
        [HttpGet]
        public ActionResult Vista()
        {
            var co = Session["Co"]?.ToString(); // opcional filtrar por CO
            var servicio = new SolicitudPedidosService();

            var vm = new SolicitudRepuestosViewModel()
            {
                EncPedido = new List<PedidoEnc> { new PedidoEnc() },
                Datos = new SolicitudRepuestosVM()
            };

            // trae la lista desde BD (te muestro abajo cómo mapear)
            vm.EncPedido = servicio.ObtenerEncPedidos(co);
            vm.Datos.Repuesto = servicio.GetRepuestos(co);
            vm.Datos.Sistema = servicio.GetSistemas();

            return View("~/Views/Principal/Pedidos.cshtml", vm);
        }

        public class SolicitudPedidosService
        {
            public List<Repuestos> GetRepuestos(string co)
            {
                var parametros = new List<Parametros>
                {
                    new Parametros("@CO", co, SqlDbType.VarChar)
                };

                DataTable dt = CapaDatos.Datos.SPObtenerDataTable("SP_GetRepuestos", parametros);

                var repuestos = new List<Repuestos>();

                if (dt == null || dt.Rows.Count == 0)
                    return repuestos;

                foreach (DataRow row in dt.Rows)
                {
                    repuestos.Add(new Repuestos
                    {
                        Codigo = row[0].ToString(), // o row["Codigo"]
                        Nombre = row[1].ToString(),  // o row["Nombre"]
                        Um = row[2].ToString(),
                        Nuevo = row[3].ToString()
                    });
                }

                return repuestos;
            }

            public List<Sistemas> GetSistemas()
            {

                DataTable dt = CapaDatos.Datos.SPObtenerDataTable("SP_GetSistemas");

                var sistemas = new List<Sistemas>();

                if (dt == null || dt.Rows.Count == 0)
                    return sistemas;

                foreach (DataRow row in dt.Rows)
                {
                    sistemas.Add(new Sistemas
                    {
                        Codigo = row[0].ToString(), // o row["Codigo"]
                        Nombre = row[1].ToString()  // o row["Nombre"]
                    });
                }

                return sistemas;
            }

            //ENCAZEBADO DE LA SOLICITUD
            public List<PedidoEnc> ObtenerEncPedidos(string co)
            {
                var parametros = new List<Parametros>();
                if (!string.IsNullOrWhiteSpace(co))
                    parametros.Add(new Parametros("@CO", co, SqlDbType.VarChar));

                DataTable dt = CapaDatos.Datos.SPObtenerDataTable("SP_GetEncPedidos", parametros);

                var lista = new List<PedidoEnc>();
                if (dt == null || dt.Rows.Count == 0) return lista;

                foreach (DataRow r in dt.Rows)
                {
                    lista.Add(new PedidoEnc
                    {
                        RowId = Convert.ToInt64(r["ROWID"]),
                        Co = r["CO"]?.ToString(),
                        TipoDocumento = r["TIPO_DOCUMENTO"]?.ToString(),
                        NroDocumento = r["NRO_DOCUMENTO"]?.ToString(),
                        FechaPedido = Convert.ToDateTime(r["FECHA_PEDIDO"]),
                        Estado = r["ESTADO"]?.ToString(),
                        Area = r["AREA"]?.ToString(),
                        CodigoMaquina = r["CODIGO_MAQUINA"]?.ToString(),
                        //CodigoSistema = r["CODIGO_SISTEMA"]?.ToString(),
                        Supervisor = r["SUPERVISOR"]?.ToString(),
                        UsuarioCreacion = r["USUARIO_CREACION"]?.ToString(),
                        FechaHoraCreacion = r["FECHAHORA_CREACION"] == DBNull.Value ? null : (DateTime?)r["FECHAHORA_CREACION"],
                        UsuarioEdicion = r["USUARIO_MODIFICACION"]?.ToString(),
                        FechaHoraEdicion = r["FECHAHORA_MODIFICACION"] == DBNull.Value ? null : (DateTime?)r["FECHAHORA_MODIFICACION"],
                        UsuarioEliminacion = r["USUARIO_ELIMINACION"]?.ToString(),
                        FechaHoraEliminacion = r["FECHAHORA_ELIMINACION"] == DBNull.Value ? null : (DateTime?)r["FECHAHORA_ELIMINACION"],
                        Observaciones = r["OBSERVACIONES"]?.ToString(),
                        ObservacionesSup = r["OBSERVACIONESSUP"]?.ToString(),
                        ObservacionesAna = r["OBSERVACIONESANA"]?.ToString(),
                        EstadoAna = r["ESTADO_ANALISTA"]?.ToString(),
                        Prioridad = r["PRIORIDAD"]?.ToString()
                    });
                }

                // ordena por más recientes
                return lista.OrderByDescending(x => x.FechaHoraCreacion).ToList();
            }

            //Detalle de Solicitud
            public List<DetallePedidoVM> GetDetallePedido(decimal rowid)
            {
                var lista = new List<DetallePedidoVM>();

                var parametros = new List<Parametros>
                {
                    new Parametros("@ROWID", rowid, SqlDbType.Decimal)
                };

                DataTable dt = CapaDatos.Datos.SPObtenerDataTable("SP_GetDetallePedido", parametros);

                if (dt == null || dt.Rows.Count == 0)
                    return lista;

                foreach (DataRow row in dt.Rows)
                {
                    lista.Add(new DetallePedidoVM
                    {
                        RowID = row["ROWID"]?.ToString(),
                        Codigo = row["COD_REPUESTO"]?.ToString(),
                        Nombre = row["DESC_REPUESTO"]?.ToString(),
                        Um = row["UM"]?.ToString(),
                        CodigoSistema = row["CODIGO_SISTEMA"]?.ToString(),
                        Cantidad = row["CANTIDAD"] == DBNull.Value ? 0 : Convert.ToDecimal(row["CANTIDAD"]),
                        Nuevo = row["NUEVO"]?.ToString(),
                        Estado = row["ESTADO_MOVIMIENTO"]?.ToString(),
                        UsuarioMovimiento = row["USUARIO_CREACION"]?.ToString(),
                        FechaHoraMovimiento = row["FECHAHORA_CREACION"] == DBNull.Value ? null : (DateTime?)row["FECHAHORA_CREACION"],
                        UsuarioEdicion = row["USUARIO_MODIFICACION"]?.ToString(),
                        FechaHoraEdicion = row["FECHAHORA_MODIFICACION"] == DBNull.Value ? null : (DateTime?)row["FECHAHORA_MODIFICACION"],
                        UsuarioEliminacion = row["USUARIO_ELIMINACION"]?.ToString(),
                        FechaHoraEliminacion = row["FECHAHORA_ELIMINACION"] == DBNull.Value ? null : (DateTime?)row["FECHAHORA_ELIMINACION"]
                    });
                }

                return lista;
            }

            //APROBAR DETALLE
            public string AprobarDetalle(string rowid, string cantidad, string usuario)
            {
                var parametros = new List<Parametros>
                {
                    new Parametros("@ROWID", rowid, SqlDbType.Decimal),
                    new Parametros("@CANTIDAD", cantidad, SqlDbType.Decimal),
                    new Parametros("@USUARIO", usuario, SqlDbType.VarChar)
                };

                DataTable dt = CapaDatos.Datos.SPObtenerDataTable("SP_AprobarDetalleSolicitud", parametros);

                if (dt == null || dt.Rows.Count == 0)
                {
                    return null;
                }

                string aprobar = dt.Rows[0]["RES"].ToString();

                return aprobar;

            }

            //CREAR NUEVO DETALLE
            public string CrearNuevoDetalle(string rowidEnc, string codigo, string nombre, string um, string sistema, string cantidad, string nuevo, string usuario)
            {
                var parametros = new List<Parametros>
                {
                    new Parametros("@ROWIDENC", rowidEnc, SqlDbType.Decimal),
                    new Parametros("@CODIGOREP", codigo, SqlDbType.Decimal),
                    new Parametros("@DESC", nombre, SqlDbType.VarChar),
                    new Parametros("@UM", um, SqlDbType.VarChar),
                    new Parametros("@SISTEMA", sistema, SqlDbType.Decimal),
                    new Parametros("@CANTIDAD", cantidad, SqlDbType.Decimal),
                    new Parametros("@NUEVO", nuevo, SqlDbType.Char),
                    new Parametros("@USUARIO", usuario, SqlDbType.VarChar)
                };

                DataTable dt = CapaDatos.Datos.SPObtenerDataTable("SP_AprobarDetalleSolicitudNuevo", parametros);

                if (dt == null || dt.Rows.Count == 0)
                {
                    return null;
                }

                string aprobar = dt.Rows[0]["RES"].ToString();

                return aprobar;

            }

            //APROBAR SOLICITUD
            public string AprobarSolicitud(string rowid, string usuario, string observacion, string prioridad)
            {
                var parametros = new List<Parametros>
                {
                    new Parametros("@ROWID", rowid, SqlDbType.Decimal),
                    new Parametros("@USUARIO", usuario, SqlDbType.VarChar),
                    new Parametros("@OBSERVACIONSUP", observacion, SqlDbType.VarChar),
                    new Parametros("@PRIORIDAD", prioridad, SqlDbType.VarChar)
                };

                DataTable dt = CapaDatos.Datos.SPObtenerDataTable("SP_AprobarSolicitud", parametros);

                if (dt == null || dt.Rows.Count == 0)
                {
                    return null;
                }

                string aprobarS = dt.Rows[0]["RES"].ToString();

                return aprobarS;

            }

            //ELIMINAR DETALLE
            public string EliminarDetalle(string rowid, string usuario)
            {
                var parametros = new List<Parametros>
                {
                    new Parametros("@ROWID", rowid, SqlDbType.Decimal),
                    new Parametros("@USUARIO", usuario, SqlDbType.VarChar)
                };

                DataTable dt = CapaDatos.Datos.SPObtenerDataTable("SP_EliminarDetalleSolicitud", parametros);

                if (dt == null || dt.Rows.Count == 0)
                {
                    return null;
                }

                string reaprobar = dt.Rows[0]["RES"].ToString();

                return reaprobar;

            }

            //ELIMINAR SOLICITUD
            public string EliminarSolicitud(string rowid, string usuario, string observacion)
            {
                var parametros = new List<Parametros>
                {
                    new Parametros("@ROWID", rowid, SqlDbType.Decimal),
                    new Parametros("@USUARIO", usuario, SqlDbType.VarChar),
                    new Parametros("@OBSERVACION", observacion, SqlDbType.VarChar)
                };

                DataTable dt = CapaDatos.Datos.SPObtenerDataTable("SP_EliminarSolicitud", parametros);

                if (dt == null || dt.Rows.Count == 0)
                {
                    return null;
                }

                string reaprobar = dt.Rows[0]["RES"].ToString();

                return reaprobar;

            }


            //ENVIAR CORREO
            public string CorreoProveedores(string rowID)
            {
                List<Parametros> LstParametros = new List<Parametros>();
                LstParametros.Add(new Parametros("@ROWID", rowID, SqlDbType.Decimal));

                string rta = "";
                DataTable dt = new DataTable();
                dt = CapaDatos.Datos.SPObtenerDataTable("SP_GetSolicitudesCorreo", LstParametros);
                if (dt.Rows.Count > 0)
                {
                    DataRow dr = dt.Rows[0];
                    string correo = dr["CORREOS"].ToString();

                    if (!string.IsNullOrEmpty(correo))
                    {
                        var sbDetalle = new System.Text.StringBuilder();

                        foreach (DataRow r in dt.Rows)
                        {
                            sbDetalle.Append("<tr>");
                            sbDetalle.Append("<td style='padding:6px; text-align:left; white-space:normal;'>" + r["DESC_REPUESTO"].ToString() + "</td>");
                            sbDetalle.Append("<td style='padding:6px; text-align:center; white-space:normal;'>" + r["CANTIDAD"].ToString() + "</td>");
                            sbDetalle.Append("<td style='padding:6px; text-align:center; white-space:normal;'>" + r["UM"].ToString() + "</td>");
                            sbDetalle.Append("</tr>");
                        }


                        string html =
                            "<div style='font-family: Arial, Helvetica, sans-serif; font-size: 14px; color:#222;'>" +

                            // ===== CABECERA: LOGO ALIAR - TITULO - LOGO FAZENDA (centrado) =====
                            "<table cellpadding='0' cellspacing='0' border='0' style='width:100%; margin:0 0 8px 0;'>" +
                            "  <tr>" +
                            "    <td style='width:20%; text-align:left; vertical-align:middle; padding:0;'>" +
                            "      <img src='https://imagenescorporativas.aliar.com.co/logos/LOGO_ALIAR.JPEG' style='max-height:100px; width:auto; display:block;' alt='Aliar' />" +
                            "    </td>" +
                            "    <td style='width:60%; text-align:center; vertical-align:middle; padding:0;'>" +
                            "      <div style='font-size:22px; font-weight:800; text-decoration:underline; line-height:1.1; margin:0;'>SOLICITUD DE COTIZACIÓN</div>" +
                            "    </td>" +
                            "    <td style='width:20%; text-align:right; vertical-align:middle; padding:0;'>" +
                            "      <img src='https://imagenescorporativas.aliar.com.co/logos/LOGO_FAZENDA.PNG' style='max-height:100px; width:auto; display:block; margin-left:auto;' alt='Fazenda' />" +
                            "    </td>" +
                            "  </tr>" +
                            "</table>" +

                            "<table border='1' cellpadding='6' cellspacing='0' style='border-collapse: collapse; width:100%; margin-bottom:12px;'>" +
                            "<tbody>" +

                            "<tr style='background-color: #f2f2f2;'>" +
                            "<td style='width:180px;'><strong>CENTRO LOGISTICO</strong></td>" +
                            "<td>" + dr["CO"].ToString() + "</td>" +
                            "</tr>" +

                            "<tr>" +
                            "<td><strong>NUMERO SOLICITUD</strong></td>" +
                            "<td>" + dr["TIPO_DOCUMENTO"].ToString() + "-" + dr["NRO_DOCUMENTO"].ToString() + "</td>" +
                            "</tr>" +

                            "<tr style='background-color: #f2f2f2;'>" +
                            "<td><strong>FECHA SOLICITUD</strong></td>" +
                            "<td>" + dr["FECHA_PEDIDO"].ToString() + "</td>" +
                            "</tr>" +

                            "<tr>" +
                            "<td><strong>OBSERVACIONES</strong></td>" +
                            "<td>" + dr["OBSERVACIONES"].ToString() + "</td>" +
                            "</tr>" +

                            "</tbody>" +
                            "</table>" +

                            "<table border='1' cellpadding='0' cellspacing='0' style='border-collapse: collapse; width:100%; table-layout:fixed;'>" +
                            "<colgroup>" +
                            "  <col />" +                     // PRODUCTO ocupa el resto
                            "  <col style='width:110px;' />" + // CANTIDAD fijo
                            "  <col style='width:70px;' />" +  // UM fijo
                            "</colgroup>" +
                            "<thead>" +
                            "<tr style='background-color: grey; color: white;'>" +
                            "<th style='padding:8px; text-align:center;'><strong>REPUESTO</strong></th>" +
                            "<th style='padding:8px; text-align:center;'><strong>CANTIDAD</strong></th>" +
                            "<th style='padding:8px; text-align:center;'><strong>UM</strong></th>" +
                            "</tr>" +
                            "</thead>" +
                            "<tbody>" +
                            sbDetalle.ToString() +
                            "</tbody>" +
                            "</table>" +


                            "</div>";



                        AlternateView htmlView =
                            AlternateView.CreateAlternateViewFromString(html,
                                                    Encoding.UTF8,
                                                    MediaTypeNames.Text.Html);

                        EnviarCorreoAlter(htmlView, correo, "SOLICITUD DE COTIZACIÓN - TALLERES ALTILLANURA");

                        return rta = "OK";
                    }
                    return rta = "NO SE ENCUENTRA CONFIGURADO NINGUN CORREO";
                }
                return rta = "EL PROCEDIMIENTO NO DEVOLVIO NINGUNA INFORMACIÓN";
            }

            public void EnviarCorreoAlter(AlternateView html, string email, string asunto)
            {
                try
                {

                    bool bolUseDefaultCredential = true;
                    string userName = "noresponder@aliar.com.co";
                    string password = "xmui bwoe ocil kwnw";
                    string senderName = "LA FAZENDA - TALLERES ALTILLANURA";
                    string emailFrom = "noresponder@aliar.com.co";
                    string smtpServer = "smtp.gmail.com";
                    int portNumber = 25;
                    var Auth = new NetworkCredential(userName, password);
                    var From = new MailAddress(emailFrom, senderName);
                    var SC = new SmtpClient(smtpServer, portNumber);
                    SC.EnableSsl = true;
                    SC.UseDefaultCredentials = bolUseDefaultCredential;


                    // Dim [To] As New MailAddress(email)
                    using (var message = new MailMessage())
                    {
                        message.AlternateViews.Add(html);
                        message.From = From;
                        foreach (string mail in email.Split(new char[] { ',' }))
                            message.To.Add(new MailAddress(mail));
                        message.Subject = asunto;
                        //message.Body = body;
                        message.IsBodyHtml = true;
                        if (SC.UseDefaultCredentials)
                        {
                            SC.Credentials = Auth;
                        }

                        SC.DeliveryMethod = SmtpDeliveryMethod.Network;
                        SC.Timeout = 100000;
                        SC.Send(message);
                    }
                }
                catch (Exception ex)
                {
                    throw new ArgumentException(ex.Message);
                }
            }

            //LLAMADO A SP DE FILEID DE IMAGENES
            public string GetDriveFileIdByCodigo(string codigo)
            {
                if (string.IsNullOrWhiteSpace(codigo))
                    return null;

                var parametros = new List<Parametros>
                {
                    new Parametros("@COD_REPUESTO", codigo.Trim(), SqlDbType.VarChar)
                };

                DataTable dt = CapaDatos.Datos.SPObtenerDataTable("SP_GetDriveFileIdByCodigo", parametros);

                if (dt == null || dt.Rows.Count == 0)
                    return null;

                // Columna: DRIVE_FILEID
                return dt.Rows[0]["DRIVE_FILEID"]?.ToString();
            }

        }

        //DEVOLVER DETALLE DEL PEDIDO
        [HttpGet]
        public JsonResult GetDetallePedido(decimal rowid)
        {
            var servicio = new SolicitudPedidosService();
            var detalle = servicio.GetDetallePedido(rowid); // List<DetallePedidoVM>
            return Json(detalle, JsonRequestBehavior.AllowGet);
        }

        //APROBAR LINEA DE REPUESTO
        [HttpPost]
        public JsonResult AprobarDetalle(string rowid, string cantidad)
        {
            var usuario = Session["Usuario"]?.ToString();
            try
            {
                var servicio = new SolicitudPedidosService();
                servicio.AprobarDetalle(rowid, cantidad, usuario);
                return Json(new { ok = true });
            }
            catch (Exception ex)
            {
                return Json(new { ok = false, message = ex.Message });
            }
        }

        //APROBAR LINEA DE REPUESTO
        [HttpPost]
        public JsonResult CrearNuevoDetalle(string rowidEnc, string codigo, string nombre, string um, string sistema, string cantidad, string nuevo)
        {
            var usuario = Session["Usuario"]?.ToString();
            try
            {
                var servicio = new SolicitudPedidosService();
                servicio.CrearNuevoDetalle(rowidEnc, codigo, nombre, um, sistema, cantidad, nuevo, usuario);
                return Json(new { ok = true });
            }
            catch (Exception ex)
            {
                return Json(new { ok = false, message = ex.Message });
            }
        }

        //ELIMINAR LINEA DE REPUESTO
        [HttpPost]
        public JsonResult EliminarDetalle(string rowid)
        {
            var usuario = Session["Usuario"]?.ToString();
            try
            {
                var servicio = new SolicitudPedidosService();
                servicio.EliminarDetalle(rowid, usuario);
                return Json(new { ok = true });
            }
            catch (Exception ex)
            {
                return Json(new { ok = false, message = ex.Message });
            }
        }

        [HttpPost]
        public JsonResult AprobarSolicitud(string rowid, string observacion, string prioridad)
        {
            var usuario = Session["Usuario"]?.ToString();

            try
            {
                var servicio = new SolicitudPedidosService();

                // 1) aprobar
                string resultado = servicio.AprobarSolicitud(rowid, usuario, observacion, prioridad);

                if (resultado != "OK")
                {
                    return Json(new
                    {
                        ok = false,
                        message = resultado ?? "NO SE PUDO APROBAR LA SOLICITUD."
                    });
                }

                //// 2) enviar correo (solo si aprobó)
                //string resultadocorreo = servicio.CorreoProveedores(rowid);

                //if (resultadocorreo != "OK")
                //{
                //    return Json(new
                //    {
                //        ok = true,
                //        message = "LA SOLICITUD SE APROBÓ, PERO NO SE PUDO ENVIAR EL CORREO: " + "ERROR, "  + resultadocorreo ?? "LA SOLICITUD SE APROBÓ, PERO NO SE PUDO ENVIAR EL CORREO."
                //    });
                //}

                // 3) todo OK
                return Json(new { ok = true, message = "SOLICITUD APROBADA Y ENVIADA AL ANALISTA." });
            }
            catch (Exception ex)
            {
                return Json(new { ok = false, message = ex.Message });
            }
        }


        //ELIMINAR SOLICITUD
        [HttpPost]
        public JsonResult EliminarSolicitud(string rowid, string observacion)
        {
            var usuario = Session["Usuario"]?.ToString();
            try
            {
                var servicio = new SolicitudPedidosService();
                servicio.EliminarSolicitud(rowid, usuario, observacion);
                return Json(new { ok = true });
            }
            catch (Exception ex)
            {
                return Json(new { ok = false, message = ex.Message });
            }
        }


        [HttpGet]
        public JsonResult GetImagenRepuesto(string codigo)
        {
            try
            {
                var servicio = new SolicitudPedidosService();

                // 1) Consultar en BD el fileId de Drive para ese código
                string fileId = servicio.GetDriveFileIdByCodigo(codigo);

                if (string.IsNullOrWhiteSpace(fileId))
                    return Json(new { ok = false, message = "SIN IMAGEN" }, JsonRequestBehavior.AllowGet);

                // 2) URL directa para mostrar en <img>
                string url = "https://drive.google.com/thumbnail?id=" + fileId;

                return Json(new { ok = true, url }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { ok = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

    }
}