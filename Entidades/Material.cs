using System;

namespace Entidades
{
    public class Material
    {
        public int IdMaterial { get; set; }
        public int IdDistribuidor { get; set; }
        public string CodigoBarra { get; set; }
        public string Nombre { get; set; }
        public decimal Precio { get; set; }
        public int Stock { get; set; }
        public string Categoria { get; set; }
        public bool Estado { get; set; }
        public string UsuarioAuditoria { get; set; }
        public DateTime FechaAuditoria { get; set; }

        public Material()
        {
            Precio = 0m;
            Stock = 0;
            Estado = true;
            UsuarioAuditoria = "";
            FechaAuditoria = DateTime.Now;
        }
    }
}
