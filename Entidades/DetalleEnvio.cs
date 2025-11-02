using System;

namespace Entidades
{
    public class DetalleEnvio
    {
        public int IdDetalleEnvio { get; set; }
        public int IdEnvio { get; set; }
        public int IdMaterial { get; set; }
        public int Cantidad { get; set; }
        public decimal CostoUnitario { get; set; }
        public decimal CostoTotal { get; set; }
        public bool Estado { get; set; }
        public string UsuarioAuditoria { get; set; }
        public DateTime FechaAuditoria { get; set; }
    }
}
