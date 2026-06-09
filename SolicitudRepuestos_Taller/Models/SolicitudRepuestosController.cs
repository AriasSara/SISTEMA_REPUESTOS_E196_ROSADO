using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace SolicitudRepuestos_Taller.Models
{

    public class SolicitudRepuestosVM
    {
        public string AreaSeleccionada { get; set; }
        public List<string> Areas { get; set; }
        public List<string> Um { get; set; }
        public string SistemaSeleccionado { get; set; }
        public List<Sistemas> Sistema { get; set; }
        public string SupervisorSeleccionado { get; set; }
        public List<Supervisores> Supervisor { get; set; }
        public string RepuestoSeleccionado { get; set; }
        public List<Repuestos> Repuesto { get; set; }

        public List<Repuestos> RepuestosSap { get; set; } = new List<Repuestos>();
        public List<Repuestos> RepuestosNuevo { get; set; } = new List<Repuestos>();
        public List<Repuestos> Sap { get; set; } = new List<Repuestos>();
        public List<Repuestos> Nuevo { get; set; } = new List<Repuestos>(); 
        public List<Repuestos> Todos { get; set; } = new List<Repuestos>();
    }

    public class PedidoRequest
    {
        public string co { get; set; }
        public string fecha { get; set; }
        public string cedula { get; set; }
        public string nombre { get; set; }
        public string area { get; set; }
        public string maquina { get; set; }
        public string sistema { get; set; }
        public string supervisor { get; set; }
        public string observacion { get; set; }

        public List<Repuestos> Sap { get; set; }
        public List<Repuestos> Nuevo { get; set; }


    }


    public class Repuestos
    {
        public string Codigo { get; set; }
        public string Nombre { get; set; }
        public string Um {  get; set; }
        public string Sistema { get; set; }
        public string Cantidad { get; set; }
        public string Nuevo { get; set; }
    }

    public class Sistemas
    {
        public string Codigo { get; set; }
        public string Nombre { get; set; }
    }

    public class Maquinas
    {
        public string Codigo { get; set; }
        public string Nombre { get; set; }
    }

    public class Supervisores
    {
        public string Cedula { get; set; }
        public string Nombre { get; set; }
    }


    public class AreaVM
    {
        public string Nombre { get; set; }
    }
}