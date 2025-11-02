using System;

namespace Entidades
{
    public class Envio
    {
        public int IdEnvio { get; set; }
        public int IdVenta { get; set; }
        public DateTime FechaEnvio { get; set; }
        public string DireccionEnvio { get; set; }
        public string VehiculoAsignado { get; set; }
        public decimal CostoEnvio { get; set; }
        public bool Estado { get; set; }
        public string UsuarioAuditoria { get; set; }
        public DateTime FechaAuditoria { get; set; }

        public Envio()
        {
            DireccionEnvio = "";
            VehiculoAsignado = "";
            FechaEnvio = DateTime.Now;
            CostoEnvio = 0m;
            Estado = true;
            UsuarioAuditoria = "";
            FechaAuditoria = DateTime.Now;
        }
    }
}
