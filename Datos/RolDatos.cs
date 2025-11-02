using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using Entidades;

namespace Datos
{
    public class RolDatos
    {
        public List<Rol> Listar(string filtro = "")
        {
            var lista = new List<Rol>();
            var cn = new Conexion();
            try
            {
                var cmd = new SqlCommand(
                    "SELECT IdRol,NombreRol,Descripcion,Pantalla,TipoPermiso,Estado,UsuarioAuditoria,FechaAuditoria " +
                    "FROM Roles WHERE NombreRol LIKE @filtro + '%'", cn.MtdAbrirConexion());
                cmd.Parameters.AddWithValue("@filtro", filtro ?? "");

                using (var dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        lista.Add(new Rol
                        {
                            IdRol = Convert.ToInt32(dr["IdRol"]),
                            NombreRol = dr["NombreRol"].ToString(),
                            Descripcion = dr["Descripcion"].ToString(),
                            Pantalla = dr["Pantalla"].ToString(),
                            TipoPermiso = dr["TipoPermiso"].ToString(),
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

        public void Insertar(Rol r)
        {
            var cn = new Conexion();
            try
            {
                var cmd = new SqlCommand(@"INSERT INTO Roles
                    (NombreRol, Descripcion, Pantalla, TipoPermiso, Estado, UsuarioAuditoria, FechaAuditoria)
                    VALUES (@NombreRol, @Descripcion, @Pantalla, @TipoPermiso, @Estado, @UsuarioAuditoria, @FechaAuditoria)", cn.MtdAbrirConexion());

                cmd.Parameters.AddWithValue("@NombreRol", r.NombreRol);
                cmd.Parameters.AddWithValue("@Descripcion", (object)r.Descripcion ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Pantalla", (object)r.Pantalla ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@TipoPermiso", (object)r.TipoPermiso ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Estado", r.Estado);
                cmd.Parameters.AddWithValue("@UsuarioAuditoria", (object)r.UsuarioAuditoria ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@FechaAuditoria", r.FechaAuditoria);
                cmd.ExecuteNonQuery();
            }
            finally { cn.MtdCerrarConexion(); }
        }

        public void Actualizar(Rol r)
        {
            var cn = new Conexion();
            try
            {
                var cmd = new SqlCommand(@"UPDATE Roles SET
                    NombreRol=@NombreRol, Descripcion=@Descripcion, Pantalla=@Pantalla, TipoPermiso=@TipoPermiso,
                    Estado=@Estado, UsuarioAuditoria=@UsuarioAuditoria, FechaAuditoria=@FechaAuditoria
                    WHERE IdRol=@IdRol", cn.MtdAbrirConexion());

                cmd.Parameters.AddWithValue("@IdRol", r.IdRol);
                cmd.Parameters.AddWithValue("@NombreRol", r.NombreRol);
                cmd.Parameters.AddWithValue("@Descripcion", (object)r.Descripcion ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Pantalla", (object)r.Pantalla ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@TipoPermiso", (object)r.TipoPermiso ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Estado", r.Estado);
                cmd.Parameters.AddWithValue("@UsuarioAuditoria", (object)r.UsuarioAuditoria ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@FechaAuditoria", r.FechaAuditoria);
                cmd.ExecuteNonQuery();
            }
            finally { cn.MtdCerrarConexion(); }
        }

        public void Eliminar(int id)
        {
            var cn = new Conexion();
            try
            {
                var cmd = new SqlCommand("DELETE FROM Roles WHERE IdRol=@id", cn.MtdAbrirConexion());
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
            }
            finally { cn.MtdCerrarConexion(); }
        }
    }
}
