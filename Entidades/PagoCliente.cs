using System;

namespace Entidades
{
    public class PagoCliente
    {
        public int IdPagoCliente { get; set; }
        public int IdVenta { get; set; }         
        public DateTime FechaPago { get; set; }
        public decimal Monto { get; set; }
        public string MetodoPago { get; set; }   
        public string Referencia { get; set; }    
        public bool Estado { get; set; }
        public string UsuarioAuditoria { get; set; }
        public DateTime FechaAuditoria { get; set; }

        public PagoCliente()
        {
            Estado = true;
            FechaPago = DateTime.Today;
            FechaAuditoria = DateTime.Now;
            MetodoPago = "Efectivo";
        }
    }
}