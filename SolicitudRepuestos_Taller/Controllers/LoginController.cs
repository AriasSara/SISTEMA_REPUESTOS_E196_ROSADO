using CapaDatos;
using SolicitudRepuestos_Taller.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web.Mvc;

namespace SolicitudRepuestos_Taller.Controllers
{
    public class LoginController : Controller
    {


        public ActionResult Index()
        {
            return View();   // SIN parámetros
        }

        public ActionResult CerrarSesion()
        {
            Session.Clear();
            Session.Abandon();
            return RedirectToAction("Index", "Login");  // o solo "Index" porque estás en el mismo controller
        }


        //public ActionResult CPass()
        //{
        //    return View("CambioContraseña");
        //}

        [HttpPost]
        public ActionResult IntentoLogin(string Usuario, string Contraseña)
        {
            string Password = Contraseña.Encriptar();

            var parametrosLogin = new List<Parametros>
            {
                new Parametros("@Usuario", Usuario, SqlDbType.VarChar),
                new Parametros("@Contraseña", Contraseña, SqlDbType.VarChar),
                new Parametros("@Funcion", "Login", SqlDbType.VarChar)
            };

            DataTable dtUsuario = CapaDatos.Datos.SPObtenerDataTable("SP_Login", parametrosLogin);

            // ⚠️ Si contiene campo Resultado y es distinto de 1
            if (dtUsuario != null && dtUsuario.Rows.Count > 0 && dtUsuario.Columns.Contains("Resultado"))
            {
                int resultado = Convert.ToInt32(dtUsuario.Rows[0]["Resultado"]);
                string mensaje = dtUsuario.Rows[0]["Mensaje"].ToString();

                if (resultado != 1)
                {
                    return Json(new { success = false, message = mensaje }, JsonRequestBehavior.AllowGet);
                }

                // Continuar si éxito
                //int RowId_Usuario = Convert.ToInt32(dtUsuario.Rows[0]["RowId"]);
                string UsuarioNombre = dtUsuario.Rows[0]["Usuario"].ToString();
                string Co = dtUsuario.Rows[0]["Co"].ToString();
                string Correo = dtUsuario.Rows[0]["Correo"].ToString();
                string Nombre = dtUsuario.Rows[0]["Nombre"].ToString();
                string Rol = dtUsuario.Rows[0]["Roles"].ToString();
                string Cedula = dtUsuario.Rows[0]["Cedula"].ToString();

                //Session["RowId_Usuario"] = RowId_Usuario;
                Session["Usuario"] = UsuarioNombre;
                Session["Co"] = Co;
                Session["Correo"] = Correo;
                Session["Nombre"] = Nombre;
                Session["Rol"] = Rol;
                Session["Cedula"] = Cedula;
                Session["CentroLogistico_OPE"] = "N/A";

                var parametrosPermisos = new List<Parametros>
                {
                    new Parametros("@Funcion", "ObtenerPermisosUsuario", SqlDbType.VarChar),
                    new Parametros("@Usuario", UsuarioNombre, SqlDbType.VarChar),
                    new Parametros("@CO", Co, SqlDbType.VarChar)
                };

                DataTable dtPermisos = CapaDatos.Datos.SPObtenerDataTable("SP_Login", parametrosPermisos);

                Session["Permisos"] = dtPermisos != null
                    ? dtPermisos.AsEnumerable().Select(r => r["Codigo"].ToString()).ToList()
                    : new List<string>();

                return Json(new { success = true }, JsonRequestBehavior.AllowGet);
            }

            return Json(new { success = false, message = "Usuario o contraseña incorrectos." }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public ActionResult CambiarPassword(string nuevaContraseña)
        {
            try
            {
                int usuarioId = Convert.ToInt32(Session["RowId_Usuario"]);
                string nuevaPassEncriptada = nuevaContraseña.Encriptar();

                var parametros = new List<Parametros>
                {
                    new Parametros("@RowId_Usuario", usuarioId, SqlDbType.Int),
                    new Parametros("@Contraseña", nuevaPassEncriptada, SqlDbType.VarChar),
                    new Parametros("@Funcion", "CambiarPassword", SqlDbType.VarChar)
                };

                CapaDatos.Datos.Execute("SP_Utilidades2", parametros);

                // Actualiza la bandera de contraseña reiniciada a false
                Session["ContraseñaReiniciada"] = false;

                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

    }
}