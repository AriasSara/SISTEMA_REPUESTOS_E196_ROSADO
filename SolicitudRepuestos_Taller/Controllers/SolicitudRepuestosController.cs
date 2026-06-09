using CapaDatos;
using SolicitudRepuestos_Taller.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Services.Description;
using System.Xml.Serialization;

namespace SolicitudRepuestos_Taller.Controllers
{
    public class SolicitudRepuestosController : Controller
    {

        [HttpGet]
        public ActionResult Vista(string CO)
        {
            // Si el CO viene de sesión (más seguro)
            if (string.IsNullOrEmpty(CO))
            {
                CO = Session["CO"]?.ToString();
            }

            // Validación básica
            if (string.IsNullOrEmpty(CO))
            {
                return RedirectToAction("Index", "Home"); // o error
            }

            var servicio = new SolicitudRepuestosService();

            var vm = new SolicitudRepuestosVM();

            vm.Supervisor = servicio.GetSupervisores(CO);
            vm.Areas = servicio.GetAreas(CO);      
            vm.Sistema = servicio.GetSistemas();
            var repuestos = servicio.GetRepuestos(CO);
            vm.RepuestosSap = repuestos.Where(r => r.Nuevo == "NO").ToList();
            vm.RepuestosNuevo = repuestos.Where(r => r.Nuevo == "SI").ToList();
            vm.Um = servicio.GetUM();


            return View("~/Views/Principal/SolicitudRepuestos.cshtml", vm);
        }



        public class SolicitudRepuestosService
        {
            public List<Supervisores> GetSupervisores(string CO)
            {
                var parametros = new List<Parametros>
                {
                    new Parametros("@CO", CO, SqlDbType.VarChar)
                };
                DataTable dt = CapaDatos.Datos.SPObtenerDataTable("SP_GetSupervisores", parametros);

                var supervisores = new List<Supervisores>();

                if (dt == null || dt.Rows.Count == 0)
                    return supervisores;

                foreach (DataRow row in dt.Rows)
                {
                    supervisores.Add(new Supervisores
                    {
                        Cedula = row[0].ToString(), // o row["Codigo"]
                        Nombre = row[1].ToString()  // o row["Nombre"]
                    });
                }

                return supervisores;
            }


            public List<string> GetAreas(string co)
            {
                var parametros = new List<Parametros>
                {
                    new Parametros("@CO", co, SqlDbType.VarChar)
                };

                DataTable dt = CapaDatos.Datos.SPObtenerDataTable("SP_GetAreas", parametros);

                var areas = new List<string>();

                if (dt == null || dt.Rows.Count == 0)
                    return areas; // lista vacía, NO null

                foreach (DataRow row in dt.Rows)
                {
                    areas.Add(row[0].ToString());
                    // o row["NombreArea"].ToString() si la columna tiene nombre
                }

                return areas;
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


            public List<Maquinas> ObtenerMaquinasPorArea(string co, string area)
            {
                var parametros = new List<Parametros>
                {
                    new Parametros("@CO", co, SqlDbType.VarChar),
                    new Parametros("@AREA", area, SqlDbType.VarChar)
                };

                DataTable dt = CapaDatos.Datos.SPObtenerDataTable("SP_GetMaquinasPorArea", parametros);

                var maquinas = new List<Maquinas>();
                if (dt == null || dt.Rows.Count == 0) return maquinas;

                foreach (DataRow row in dt.Rows)
                {
                    maquinas.Add(new Maquinas
                    {
                        Codigo = row[0].ToString(), // o row["CODIGO"]
                        Nombre = row[1].ToString()  // o row["NOMBRE"]
                    });
                }

                return maquinas;
            }

            public List<string> GetUM()
            {
                DataTable dt = CapaDatos.Datos.SPObtenerDataTable("SP_GetUM");

                var um = new List<string>();

                if (dt == null || dt.Rows.Count == 0)
                    return um; // lista vacía, NO null

                foreach (DataRow row in dt.Rows)
                {
                    um.Add(row[0].ToString());
                    // o row["NombreArea"].ToString() si la columna tiene nombre
                }

                return um;
            }

            public string CrearPedido(string co,string fecha,string cedula,string nombre,string area,
                string maquina, string supervisor, string observacion, string usuario, List<Repuestos> todos)
            {


                try
                {
                    string xml = SerializarXML(todos);

                    var parametros = new List<Parametros>
                    {
                        new Parametros("@CO", co, SqlDbType.VarChar),
                        new Parametros("@FECHA", fecha, SqlDbType.VarChar),
                        new Parametros("@CEDULA", cedula, SqlDbType.VarChar),
                        new Parametros("@NOMBRE", nombre, SqlDbType.VarChar),
                        new Parametros("@AREA", area, SqlDbType.VarChar),
                        new Parametros("@MAQUINA", maquina, SqlDbType.VarChar),
                        //new Parametros("@SISTEMA", sistema, SqlDbType.VarChar),
                        new Parametros("@SUPERVISOR", supervisor, SqlDbType.VarChar),
                        new Parametros("@OBSERVACION", observacion, SqlDbType.VarChar),
                        new Parametros("@USUARIO", usuario, SqlDbType.VarChar),
                        new Parametros("@XML", xml, SqlDbType.VarChar)
                    };

                    DataTable nroPedido = CapaDatos.Datos.SPObtenerDataTable("SP_CrearSolicitud", parametros);

                    if (nroPedido == null || nroPedido.Rows.Count == 0)
                    {
                        return null;
                    }

                    string consecutivo = nroPedido.Rows[0]["Consecutivo"].ToString();

                    return consecutivo;
                }
                catch (Exception ex)
                {
                    return ex.Message;
                }
            }
            public string SerializarXML(List<Repuestos> lista)
            {
                var serializer = new XmlSerializer(typeof(List<Repuestos>));

                using (var sw = new StringWriter())
                {
                    serializer.Serialize(sw, lista);
                    return sw.ToString();
                }
            }

        }

        [HttpGet]
        public JsonResult GetMaquinasPorArea(string area)
        {
            var co = Session["Co"]?.ToString();

            var servicio = new SolicitudRepuestosService();
            var maquinas = servicio.ObtenerMaquinasPorArea(co, area);

            return Json(maquinas, JsonRequestBehavior.AllowGet);
        }

        public JsonResult CrearPedido(PedidoRequest req)
        {
            if (req == null)
                return Json("Request llegó null");

            // aquí YA no es null:
            string co = req.co;
            string fecha = req.fecha;
            string cedula = req.cedula;
            string nombre = req.nombre;
            string area = req.area;
            string maquina = req.maquina;
            //string sistema = req.sistema;
            string supervisor = req.supervisor;
            string observacion = req.observacion;
            var usuario = Session["Usuario"]?.ToString();

            //detalle
            var sap = req.Sap ?? new List<Repuestos>();
            var nuevo = req.Nuevo ?? new List<Repuestos>();

            // Unir en una sola lista
            var todos = new List<Repuestos>();
            todos.AddRange(sap);
            todos.AddRange(nuevo);

            try
            {
                var servicio = new SolicitudRepuestosService();
                string consecutivo = servicio.CrearPedido(co, fecha, cedula, nombre, area, maquina, supervisor, observacion, usuario, todos);

                return Json(new
                {
                    ok = true,
                    consecutivo = consecutivo,
                    message = "Pedido creado correctamente"
                });
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    ok = false,
                    message = ex.Message
                });
            }
        }




    }
}
