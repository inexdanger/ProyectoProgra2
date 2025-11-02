using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using Entidades;

namespace Datos
{
    public class EnvioDatos
    {
        private static DateTime SafeSqlDate(DateTime dt)
        {
            var min = new DateTime(1753, 1, 1);
            return dt < min ? DateTime.Now : dt;
        }

        public List<Envio> Listar(string filtro = "")
        {
            var lista = new List<Envio>();
            var cnx = new Conexion();
            SqlConnection cn = null;

            try
            {
                cn = cnx.MtdAbrirConexion();

                var cmd = new SqlCommand(@"
                    SELECT IdEnvio, IdVenta, FechaEnvio, DireccionEnvio, VehiculoAsignado,
                           CostoEnvio, Estado, UsuarioAuditoria, FechaAuditoria
                    FROM Envios
                    WHERE (@filtro = '')
                       OR CAST(IdEnvio AS NVARCHAR) LIKE @like
                       OR CAST(IdVenta AS NVARCHAR) LIKE @like
                       OR DireccionEnvio LIKE @like
                       OR VehiculoAsignado LIKE @like
                    ORDER BY IdEnvio DESC;", cn);

                if (filtro == null) filtro = "";
                cmd.Parameters.AddWithValue("@filtro", filtro);
                cmd.Parameters.AddWithValue("@like", "%" + filtro + "%");

                using (var dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        var e = new Envio
                        {
                            IdEnvio = Convert.ToInt32(dr["IdEnvio"]),
                            IdVenta = Convert.ToInt32(dr["IdVenta"]),
                            FechaEnvio = dr["FechaEnvio"] == DBNull.Value ? DateTime.Now : Convert.ToDateTime(dr["FechaEnvio"]),
                            DireccionEnvio = dr["DireccionEnvio"]?.ToString(),
                            VehiculoAsignado = dr["VehiculoAsignado"]?.ToString(),
                            CostoEnvio = dr["CostoEnvio"] == DBNull.Value ? 0m : Convert.ToDecimal(dr["CostoEnvio"]),
                            Estado = dr["Estado"] != DBNull.Value && Convert.ToBoolean(dr["Estado"]),
                            UsuarioAuditoria = dr["UsuarioAuditoria"]?.ToString(),
                            FechaAuditoria = dr["FechaAuditoria"] == DBNull.Value ? DateTime.Now : Convert.ToDateTime(dr["FechaAuditoria"])
                        };
                        lista.Add(e);
                    }
                }
            }
            finally
            {
                cnx.MtdCerrarConexion();
            }

            return lista;
        }

        public void Insertar(Envio e)
        {
            var cnx = new Conexion();
            SqlConnection cn = null;

            try
            {
                cn = cnx.MtdAbrirConexion();

                var cmd = new SqlCommand(@"
                    INSERT INTO Envios
                        (IdVenta, FechaEnvio, DireccionEnvio, VehiculoAsignado, CostoEnvio,
                         Estado, UsuarioAuditoria, FechaAuditoria)
                    VALUES
                        (@IdVenta, @FechaEnvio, @DireccionEnvio, @VehiculoAsignado, @CostoEnvio,
                         @Estado, @UsuarioAuditoria, @FechaAuditoria);", cn);

                cmd.Parameters.AddWithValue("@IdVenta", e.IdVenta);
                cmd.Parameters.AddWithValue("@FechaEnvio", SafeSqlDate(e.FechaEnvio));
                cmd.Parameters.AddWithValue("@DireccionEnvio", (object)e.DireccionEnvio ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@VehiculoAsignado", (object)e.VehiculoAsignado ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@CostoEnvio", e.CostoEnvio);
                cmd.Parameters.AddWithValue("@Estado", e.Estado);
                cmd.Parameters.AddWithValue("@UsuarioAuditoria", (object)e.UsuarioAuditoria ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@FechaAuditoria", SafeSqlDate(e.FechaAuditoria));

                cmd.ExecuteNonQuery();
            }
            finally
            {
                cnx.MtdCerrarConexion();
            }
        }

        public void Actualizar(Envio e)
        {
            var cnx = new Conexion();
            SqlConnection cn = null;

            try
            {
                cn = cnx.MtdAbrirConexion();

                var cmd = new SqlCommand(@"
                    UPDATE Envios SET
                        IdVenta=@IdVenta,
                        FechaEnvio=@FechaEnvio,
                        DireccionEnvio=@DireccionEnvio,
                        VehiculoAsignado=@VehiculoAsignado,
                        CostoEnvio=@CostoEnvio,
                        Estado=@Estado,
                        UsuarioAuditoria=@UsuarioAuditoria,
                        FechaAuditoria=@FechaAuditoria
                    WHERE IdEnvio=@IdEnvio;", cn);

                cmd.Parameters.AddWithValue("@IdEnvio", e.IdEnvio);
                cmd.Parameters.AddWithValue("@IdVenta", e.IdVenta);
                cmd.Parameters.AddWithValue("@FechaEnvio", SafeSqlDate(e.FechaEnvio));
                cmd.Parameters.AddWithValue("@DireccionEnvio", (object)e.DireccionEnvio ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@VehiculoAsignado", (object)e.VehiculoAsignado ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@CostoEnvio", e.CostoEnvio);
                cmd.Parameters.AddWithValue("@Estado", e.Estado);
                cmd.Parameters.AddWithValue("@UsuarioAuditoria", (object)e.UsuarioAuditoria ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@FechaAuditoria", SafeSqlDate(e.FechaAuditoria));

                cmd.ExecuteNonQuery();
            }
            finally
            {
                cnx.MtdCerrarConexion();
            }
        }

        public void Eliminar(int id)
        {
            var cnx = new Conexion();
            SqlConnection cn = null;

            try
            {
                cn = cnx.MtdAbrirConexion();
                var cmd = new SqlCommand("DELETE FROM Envios WHERE IdEnvio=@id;", cn);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
            }
            finally
            {
                cnx.MtdCerrarConexion();
            }
        }
    }
}
