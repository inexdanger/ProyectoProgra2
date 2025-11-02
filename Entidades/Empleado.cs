using System;

namespace Entidades
{
    public class Empleado
    {
        public int IdEmpleado { get; set; }
        public string Nombres { get; set; } = "";
        public string Telefono { get; set; } = "";
        public string Correo { get; set; } = "";
        public string Cargo { get; set; } = "";
        public decimal SalarioBase { get; set; } = 0m;
        public DateTime FechaIngreso { get; set; } = DateTime.Now;
        public bool Estado { get; set; } = true;
        public string UsuarioAuditoria { get; set; } = "";
        public DateTime FechaAuditoria { get; set; } = DateTime.Now;
    }
}
