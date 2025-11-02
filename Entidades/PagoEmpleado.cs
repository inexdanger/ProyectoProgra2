using System;

namespace Entidades
{
    public class PagoEmpleado
    {
        public int IdPagoEmpleado { get; set; }
        public int IdEmpleado { get; set; }
        public int Anio { get; set; }
        public int Mes { get; set; }

        public decimal SueldoBase { get; set; }
        public int HorasExtras { get; set; }
        public decimal Bonificacion { get; set; }
        public decimal Descuento { get; set; }
        public decimal TotalPago { get; set; }

        public DateTime FechaPago { get; set; }
        public string MetodoPago { get; set; }
        public bool Estado { get; set; }

        public string UsuarioAuditoria { get; set; }
        public DateTime FechaAuditoria { get; set; }
    }
}
