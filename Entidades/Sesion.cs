namespace Entidades
{
    public static class Sesion
    {
        public static Usuario UsuarioActual { get; set; }
        public static bool IsLogged => UsuarioActual != null;

        public static bool EsAdmin => UsuarioActual?.IdRol == 1;
        public static bool EsVentas => UsuarioActual?.IdRol == 2;
        public static bool EsBodega => UsuarioActual?.IdRol == 3;
    }
}