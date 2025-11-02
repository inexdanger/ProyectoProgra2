using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using Entidades;

namespace Datos
{
    public class DetalleEnvioDatos
    {
        private readonly Conexion conexion = new Conexion();

        public List<DetalleEnvio> Listar(string filtro = "")
        {
            var lista = new List<DetalleEnvio>();
            var cn = conexion.MtdAbrirConexion();

            try
            {
                var cmd = new SqlCommand(@"
                    SELECT 
                        IdDetalleEnvio,
                        IdEnvio,
                        IdMaterial,
                        Cantidad,
                        CostoUnitario,
                        CostoTotal,
                        Estado,
                        UsuarioAuditoria,
                        FechaAuditoria
                    FROM DetalleEnvios
                    WHERE (@filtro = '' OR CAST(IdDetalleEnvio AS NVARCHAR(20)) LIKE @like)
                    ORDER BY IdDetalleEnvio DESC;", cn);

                cmd.Parameters.AddWithValue("@filtro", filtro ?? "");
                cmd.Parameters.AddWithValue("@like", "%" + (filtro ?? "") + "%");

                using (var dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        lista.Add(new DetalleEnvio
                        {
                            IdDetalleEnvio = Convert.ToInt32(dr["IdDetalleEnvio"]),
                            IdEnvio = Convert.ToInt32(dr["IdEnvio"]),
                            IdMaterial = Convert.ToInt32(dr["IdMaterial"]),
                            Cantidad = Convert.ToInt32(dr["Cantidad"]),
                            CostoUnitario = Convert.ToDecimal(dr["CostoUnitario"]),
                            CostoTotal = Convert.ToDecimal(dr["CostoTotal"]),
                            Estado = Convert.ToBoolean(dr["Estado"]),
                            UsuarioAuditoria = dr["UsuarioAuditoria"] == DBNull.Value ? "" : dr["UsuarioAuditoria"].ToString(),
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

        public void Insertar(DetalleEnvio d)
        {
            var cn = conexion.MtdAbrirConexion();
            try
            {
                 var costoTotal = d.Cantidad * d.CostoUnitario;

                var cmd = new SqlCommand(@"
                    INSERT INTO DetalleEnvios
                        (IdEnvio,
                         IdMaterial,
                         Cantidad,
                         CostoUnitario,
                         CostoTotal,
                         Estado,
                         UsuarioAuditoria,
                         FechaAuditoria)
                    VALUES
                        (@IdEnvio,
                         @IdMaterial,
                         @Cantidad,
                         @CostoUnitario,
                         @CostoTotal,
                         @Estado,
                         @UsuarioAuditoria,
                         @FechaAuditoria);", cn);

                cmd.Parameters.AddWithValue("@IdEnvio", d.IdEnvio);
                cmd.Parameters.AddWithValue("@IdMaterial", d.IdMaterial);
                cmd.Parameters.AddWithValue("@Cantidad", d.Cantidad);
                cmd.Parameters.AddWithValue("@CostoUnitario", d.CostoUnitario);
                cmd.Parameters.AddWithValue("@CostoTotal", costoTotal);
                cmd.Parameters.AddWithValue("@Estado", d.Estado);
                cmd.Parameters.AddWithValue("@UsuarioAuditoria",
                    string.IsNullOrWhiteSpace(d.UsuarioAuditoria) ? Environment.UserName : d.UsuarioAuditoria);
                cmd.Parameters.AddWithValue("@FechaAuditoria",
                    d.FechaAuditoria == default ? DateTime.Now : d.FechaAuditoria);

                cmd.ExecuteNonQuery();
            }
            finally
            {
                conexion.MtdCerrarConexion();
            }
        }

        public void Actualizar(DetalleEnvio d)
        {
            var cn = conexion.MtdAbrirConexion();
            try
            {
                var costoTotal = d.Cantidad * d.CostoUnitario;

                var cmd = new SqlCommand(@"
                    UPDATE DetalleEnvios SET
                        IdEnvio = @IdEnvio,
                        IdMaterial = @IdMaterial,
                        Cantidad = @Cantidad,
                        CostoUnitario = @CostoUnitario,
                        CostoTotal = @CostoTotal,
                        Estado = @Estado,
                        UsuarioAuditoria = @UsuarioAuditoria,
                        FechaAuditoria = @FechaAuditoria
                    WHERE IdDetalleEnvio = @IdDetalleEnvio;", cn);

                cmd.Parameters.AddWithValue("@IdDetalleEnvio", d.IdDetalleEnvio);
                cmd.Parameters.AddWithValue("@IdEnvio", d.IdEnvio);
                cmd.Parameters.AddWithValue("@IdMaterial", d.IdMaterial);
                cmd.Parameters.AddWithValue("@Cantidad", d.Cantidad);
                cmd.Parameters.AddWithValue("@CostoUnitario", d.CostoUnitario);
                cmd.Parameters.AddWithValue("@CostoTotal", costoTotal);
                cmd.Parameters.AddWithValue("@Estado", d.Estado);
                cmd.Parameters.AddWithValue("@UsuarioAuditoria",
                    string.IsNullOrWhiteSpace(d.UsuarioAuditoria) ? Environment.UserName : d.UsuarioAuditoria);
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
            var cn = conexion.MtdAbrirConexion();
            try
            {
                var cmd = new SqlCommand(
                    "DELETE FROM DetalleEnvios WHERE IdDetalleEnvio = @id",
                    cn
                );
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
            }
            finally
            {
                conexion.MtdCerrarConexion();
            }
        }
    }
}
