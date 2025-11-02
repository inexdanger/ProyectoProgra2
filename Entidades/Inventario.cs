using System;

namespace Entidades
{
    public class Inventario
    {
        public int IdInventario { get; set; }
        public int IdSucursal { get; set; }
        public int IdMaterial { get; set; }
        public int Cantidad { get; set; }
        public DateTime FechaUltimaActualizacion { get; set; }
        public int StockMinimo { get; set; }
        public bool Estado { get; set; }
        public string UsuarioAuditoria { get; set; }
        public DateTime FechaAuditoria { get; set; }

        public Inventario()
        {
            Cantidad = 0;
            StockMinimo = 0;
            FechaUltimaActualizacion = DateTime.Today;
            Estado = true;
            UsuarioAuditoria = "";
            FechaAuditoria = DateTime.Now;
        }
    }
}
