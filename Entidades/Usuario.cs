using System;

namespace Entidades
{
    public class Usuario
    {
        public int IdUsuario { get; set; }
        public int IdEmpleado { get; set; }
        public int IdRol { get; set; }
        public string NombreUsuario { get; set; }
        public string Clave { get; set; }
        public bool Estado { get; set; }
        public string UsuarioAuditoria { get; set; }
        public DateTime FechaAuditoria { get; set; }
    }
}
