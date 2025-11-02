using System;

namespace Entidades
{
    public class Cliente
    {
        public int IdCliente { get; set; }
        public string Nombres { get; set; }
        public string Nit { get; set; }
        public string Telefono { get; set; }
        public string Direccion { get; set; }
        public string Departamento { get; set; }
        public string TipoCliente { get; set; }
        public bool Estado { get; set; }
        public string UsuarioAuditoria { get; set; }
        public DateTime FechaAuditoria { get; set; }
    }
}
