using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using Entidades;

namespace Datos
{
    public class UsuarioDatos
    {
        public List<Usuario> Listar(string filtro = "")
        {
            var lista = new List<Usuario>();
            var cn = new Conexion();
            try
            {
                var cmd = new SqlCommand(
                    "SELECT IdUsuario, IdEmpleado, IdRol, NombreUsuario, Clave, Estado, UsuarioAuditoria, FechaAuditoria " +
                    "FROM Usuarios WHERE NombreUsuario LIKE @filtro + '%'", cn.MtdAbrirConexion());
                cmd.Parameters.AddWithValue("@filtro", filtro ?? "");

                using (var dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        lista.Add(new Usuario
                        {
                            IdUsuario = Convert.ToInt32(dr["IdUsuario"]),
                            IdEmpleado = Convert.ToInt32(dr["IdEmpleado"]),
                            IdRol = Convert.ToInt32(dr["IdRol"]),
                            NombreUsuario = dr["NombreUsuario"].ToString(),
                            Clave = dr["Clave"].ToString(),
                            Estado = Convert.ToBoolean(dr["Estado"]),
                            UsuarioAuditoria = dr["UsuarioAuditoria"].ToString(),
                            FechaAuditoria = Convert.ToDateTime(dr["FechaAuditoria"])
                        });
                    }
                }
            }
            finally { cn.MtdCerrarConexion(); }

            return lista;
        }

        public void Insertar(Usuario u)
        {
            var cn = new Conexion();
            try
            {
                var cmd = new SqlCommand(@"INSERT INTO Usuarios
                    (IdEmpleado, IdRol, NombreUsuario, Clave, Estado, UsuarioAuditoria, FechaAuditoria)
                    VALUES (@IdEmpleado, @IdRol, @NombreUsuario, @Clave, @Estado, @UsuarioAuditoria, @FechaAuditoria)", cn.MtdAbrirConexion());

                cmd.Parameters.AddWithValue("@IdEmpleado", u.IdEmpleado);
                cmd.Parameters.AddWithValue("@IdRol", u.IdRol);
                cmd.Parameters.AddWithValue("@NombreUsuario", u.NombreUsuario);
                cmd.Parameters.AddWithValue("@Clave", u.Clave);
                cmd.Parameters.AddWithValue("@Estado", u.Estado);
                cmd.Parameters.AddWithValue("@UsuarioAuditoria", (object)u.UsuarioAuditoria ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@FechaAuditoria", u.FechaAuditoria);
                cmd.ExecuteNonQuery();
            }
            finally { cn.MtdCerrarConexion(); }
        }

        public void Actualizar(Usuario u)
        {
            var cn = new Conexion();
            try
            {
                var cmd = new SqlCommand(@"UPDATE Usuarios SET
                    IdEmpleado=@IdEmpleado, IdRol=@IdRol, NombreUsuario=@NombreUsuario,
                    Clave=@Clave, Estado=@Estado, UsuarioAuditoria=@UsuarioAuditoria, FechaAuditoria=@FechaAuditoria
                    WHERE IdUsuario=@IdUsuario", cn.MtdAbrirConexion());

                cmd.Parameters.AddWithValue("@IdUsuario", u.IdUsuario);
                cmd.Parameters.AddWithValue("@IdEmpleado", u.IdEmpleado);
                cmd.Parameters.AddWithValue("@IdRol", u.IdRol);
                cmd.Parameters.AddWithValue("@NombreUsuario", u.NombreUsuario);
                cmd.Parameters.AddWithValue("@Clave", u.Clave);
                cmd.Parameters.AddWithValue("@Estado", u.Estado);
                cmd.Parameters.AddWithValue("@UsuarioAuditoria", (object)u.UsuarioAuditoria ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@FechaAuditoria", u.FechaAuditoria);
                cmd.ExecuteNonQuery();
            }
            finally { cn.MtdCerrarConexion(); }
        }

        public void Eliminar(int id)
        {
            var cn = new Conexion();
            try
            {
                var cmd = new SqlCommand("DELETE FROM Usuarios WHERE IdUsuario=@id", cn.MtdAbrirConexion());
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
            }
            finally { cn.MtdCerrarConexion(); }
        }
        public Usuario Autenticar(string usuario, string clave)
        {
            var cn = new Conexion();
            try
            {
                var cmd = new SqlCommand(@"
                    SELECT TOP 1 IdUsuario, IdEmpleado, IdRol, NombreUsuario, Clave, Estado, UsuarioAuditoria, FechaAuditoria
                    FROM Usuarios
                    WHERE NombreUsuario = @u AND Clave = @c AND Estado = 1", cn.MtdAbrirConexion());
                cmd.Parameters.AddWithValue("@u", usuario ?? "");
                cmd.Parameters.AddWithValue("@c", clave ?? "");

                using (var dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        return new Usuario
                        {
                            IdUsuario = Convert.ToInt32(dr["IdUsuario"]),
                            IdEmpleado = Convert.ToInt32(dr["IdEmpleado"]),
                            IdRol = Convert.ToInt32(dr["IdRol"]),
                            NombreUsuario = dr["NombreUsuario"].ToString(),
                            Clave = dr["Clave"].ToString(),
                            Estado = Convert.ToBoolean(dr["Estado"]),
                            UsuarioAuditoria = dr["UsuarioAuditoria"].ToString(),
                            FechaAuditoria = Convert.ToDateTime(dr["FechaAuditoria"])
                        };
                    }
                }
                return null;
            }
            finally { cn.MtdCerrarConexion(); }
        }
    }   
}
