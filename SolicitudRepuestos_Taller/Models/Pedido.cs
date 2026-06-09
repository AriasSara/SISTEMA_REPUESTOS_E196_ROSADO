using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace SolicitudRepuestos_Taller.Models
{
    public class Solicitudes
    {
        public List<PedidoEnc> PedidoEnc { get; set; }
    }

    public class PedidoEnc
    {
        public long RowId { get; set; }
        public string Co { get; set; }
        public string TipoDocumento { get; set; }
        public string NroDocumento { get; set; }
        public DateTime FechaPedido { get; set; }
        public string Estado { get; set; }
        public string Area { get; set; }
        public string CodigoMaquina { get; set; }
        public string Supervisor { get; set; }
        public string UsuarioCreacion { get; set; }
        public DateTime? FechaHoraCreacion { get; set; }
        public string UsuarioEdicion { get; set; }
        public DateTime? FechaHoraEdicion { get; set; }
        public string UsuarioEliminacion { get; set; }
        public DateTime? FechaHoraEliminacion { get; set; }
        public string Observaciones { get; set; }
        public string ObservacionesSup { get; set; }
        public string ObservacionesAna { get; set; }
        public string EstadoAna { get; set; }
        public string Prioridad { get; set; }

        // Extra para mostrar bonito:
        public string Pedido => $"{TipoDocumento}-{NroDocumento}";
    }

    public class DetallePedidoVM
    {
        public string RowID { get; set; }
        public string Codigo { get; set; }
        public string Nombre { get; set; }
        public string Um { get; set; }
        public string CodigoSistema { get; set; }
        public decimal Cantidad { get; set; }
        public string Nuevo { get; set; }
        public string Estado { get; set; }
        public string UsuarioMovimiento { get; set; }
        public DateTime? FechaHoraMovimiento { get; set; }
        public string UsuarioEdicion { get; set; }
        public DateTime? FechaHoraEdicion { get; set; }
        public string UsuarioEliminacion { get; set; }
        public DateTime? FechaHoraEliminacion { get; set; }
    }

    public class ConsolidadoSolicitudes
    {
        public string Co { get; set; }
        public string DescripcionCO { get; set; }
        public string TipoDocumento { get; set; }
        public string NroDocumento { get; set; }
        public DateTime? FechaPedido { get; set; }
        public string Estado { get; set; }
        public string Area { get; set; }
        public string CodigoMaquina { get; set; }
        public string DescMaquina { get; set; }
        public string CodigoSistema { get; set; }
        public string DescSistema { get; set; }
        public string UsuarioCreacion { get; set; }
        public DateTime? FechaHoraCreacion { get; set; }
        public string UsuarioEdicion { get; set; }
        public DateTime? FechaHoraEdicion { get; set; }
        public string UsuarioEliminacion { get; set; }
        public DateTime? FechaHoraEliminacion { get; set; }
        public string Observaciones { get; set; }
        public string CantidadRep { get; set; }
        public string CantidadRepAprobados { get; set; }
        public string CantidadRepEliminados { get; set; }
        public string CantidadRepPendApro { get; set; }
        public string CantidadRepNuevos { get; set; }
        public string CantidadRepSap { get; set; }

    }


    public class DashItemEstado
    {
        public string Label { get; set; }
        public int Total { get; set; }
    }

    public class DashSupervisores
    {
        public string Nombre { get; set; }
        public int Total { get; set; }
    }

    public class SolicitudRepuestosViewModel
    {
        public SolicitudRepuestosVM Datos { get; set; }
        //public PedidoEnc EncPedidos { get; set; }
        public string PedidoSeleccionado { get; set; }
        public List<PedidoEnc> EncPedido { get; set; }
    }

}