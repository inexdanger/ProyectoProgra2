using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using Entidades;

namespace Datos
{
    public class DistribuidorDatos
    {
        private readonly Conexion conexion = new Conexion();

        public List<Distribuidor> Listar(string filtro)
        {
            var lista = new List<Distribuidor>();

            try
            {
                var cn = conexion.MtdAbrirConexion();

                if (filtro == null)
                    filtro = string.Empty;

                var cmd = new SqlCommand(@"
                    SELECT IdDistribuidor,
                           Nombre,
                           Telefono,
                           Correo,
                           Direccion,
                           Estado,
                           UsuarioAuditoria,
                           FechaAuditoria
                    FROM Distribuidores
                    WHERE (@filtro = '')
                       OR (Nombre    LIKE @like
                        OR Correo    LIKE @like
                        OR Direccion LIKE @like)
                    ORDER BY IdDistribuidor DESC;", cn);

                cmd.Parameters.AddWithValue("@filtro", filtro);
                cmd.Parameters.AddWithValue("@like", "%" + filtro + "%");

                using (var dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        lista.Add(new Distribuidor
                        {
                            IdDistribuidor = Convert.ToInt32(dr["IdDistribuidor"]),
                            Nombre = dr["Nombre"]?.ToString() ?? "",
                            Telefono = dr["Telefono"]?.ToString() ?? "",
                            Correo = dr["Correo"]?.ToString() ?? "",
                            Direccion = dr["Direccion"]?.ToString() ?? "",
                            Estado = Convert.ToBoolean(dr["Estado"]),
                            UsuarioAuditoria = dr["UsuarioAuditoria"] == DBNull.Value
                                ? ""
                                : dr["UsuarioAuditoria"].ToString(),
                            FechaAuditoria = Convert.ToDateTime(dr["FechaAuditoria"])
                        });
                    }
                }
            }
            finally
            {
                conexion.MtdCerrarConexion();
            }

            return lista;
        }

        public void Insertar(Distribuidor d)
        {
            try
            {
                var cn = conexion.MtdAbrirConexion();
                var cmd = new SqlCommand(@"
                    INSERT INTO Distribuidores
                        (Nombre,
                         Telefono,
                         Correo,
                         Direccion,
                         Estado,
                         UsuarioAuditoria,
                         FechaAuditoria)
                    VALUES
                        (@Nombre,
                         @Telefono,
                         @Correo,
                         @Direccion,
                         @Estado,
                         @UsuarioAuditoria,
                         @FechaAuditoria);", cn);

                cmd.Parameters.AddWithValue("@Nombre", d.Nombre ?? "");
                cmd.Parameters.AddWithValue("@Telefono", (object)(d.Telefono ?? "") ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Correo", (object)(d.Correo ?? "") ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Direccion", (object)(d.Direccion ?? "") ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Estado", d.Estado);
                cmd.Parameters.AddWithValue("@UsuarioAuditoria",
                    (object)(string.IsNullOrWhiteSpace(d.UsuarioAuditoria) ? Environment.UserName : d.UsuarioAuditoria) ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@FechaAuditoria",
                    d.FechaAuditoria == default ? DateTime.Now : d.FechaAuditoria);

                cmd.ExecuteNonQuery();
            }
            finally
            {
                conexion.MtdCerrarConexion();
            }
        }

        public void Actualizar(Distribuidor d)
        {
            try
            {
                var cn = conexion.MtdAbrirConexion();
                var cmd = new SqlCommand(@"
                    UPDATE Distribuidores SET
                        Nombre = @Nombre,
                        Telefono = @Telefono,
                        Correo = @Correo,
                        Direccion = @Direccion,
                        Estado = @Estado,
                        UsuarioAuditoria = @UsuarioAuditoria,
                        FechaAuditoria = @FechaAuditoria
                    WHERE IdDistribuidor = @IdDistribuidor;", cn);

                cmd.Parameters.AddWithValue("@IdDistribuidor", d.IdDistribuidor);
                cmd.Parameters.AddWithValue("@Nombre", d.Nombre ?? "");
                cmd.Parameters.AddWithValue("@Telefono", (object)(d.Telefono ?? "") ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Correo", (object)(d.Correo ?? "") ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Direccion", (object)(d.Direccion ?? "") ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Estado", d.Estado);
                cmd.Parameters.AddWithValue("@UsuarioAuditoria",
                    (object)(string.IsNullOrWhiteSpace(d.UsuarioAuditoria) ? Environment.UserName : d.UsuarioAuditoria) ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@FechaAuditoria",
                    d.FechaAuditoria == default ? DateTime.Now : d.FechaAuditoria);

                cmd.ExecuteNonQuery();
            }
            finally
            {
                conexion.MtdCerrarConexion();
            }
        }

        public void Eliminar(int id)
        {
            try
            {
                var cn = conexion.MtdAbrirConexion();
                var cmd = new SqlCommand(
                    "DELETE FROM Distribuidores WHERE IdDistribuidor=@Id;",
                    cn
                );

                cmd.Parameters.AddWithValue("@Id", id);
                cmd.ExecuteNonQuery();
            }
            finally
            {
                conexion.MtdCerrarConexion();
            }
        }
    }
}
