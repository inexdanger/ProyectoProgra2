using System;

namespace Entidades
{
    public class Distribuidor
    {
        public int IdDistribuidor { get; set; }
        public string Nombre { get; set; } = "";
        public string Telefono { get; set; } = "";
        public string Correo { get; set; } = "";
        public string Direccion { get; set; } = "";
        public bool Estado { get; set; }
        public string UsuarioAuditoria { get; set; } = "";
        public DateTime FechaAuditoria { get; set; }

        public Distribuidor()
        {
            Estado = true;
            FechaAuditoria = DateTime.Now;
        }
    }
}
