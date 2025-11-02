using System;

namespace Entidades
{
    public class PagoDistribuidor
    {
        public int IdPagoDistribuidor { get; set; }
        public int IdDistribuidor { get; set; }
        public DateTime FechaPago { get; set; }
        public decimal Monto { get; set; }
        public string MetodoPago { get; set; }
        public string Referencia { get; set; }
        public bool Estado { get; set; }
        public string UsuarioAuditoria { get; set; }
        public DateTime FechaAuditoria { get; set; }

        public PagoDistribuidor()
        {
            Estado = true;
            FechaPago = DateTime.Today;
            FechaAuditoria = DateTime.Now;
            MetodoPago = "Efectivo";
        }
    }
}
