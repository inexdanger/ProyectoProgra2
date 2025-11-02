using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using Entidades;

namespace Datos
{
    public class DetalleVentaDatos
    {
        private readonly Conexion conexion = new Conexion();

        public List<DetalleVenta> Listar(string filtro)
        {
            var lista = new List<DetalleVenta>();

            try
            {
                if (filtro == null) filtro = string.Empty;

                var cn = conexion.MtdAbrirConexion();
                var cmd = new SqlCommand(@"
                    SELECT IdDetalleVenta,
                           IdVenta,
                           IdMaterial,
                           Cantidad,
                           PrecioUnitario,
                           Descuento,
                           Impuesto,
                           Total,
                           Estado,
                           UsuarioAuditoria,
                           FechaAuditoria
                    FROM DetalleVentas
                    WHERE (@filtro = '' 
                        OR CAST(IdVenta AS NVARCHAR(20)) LIKE @like
                        OR CAST(IdDetalleVenta AS NVARCHAR(20)) LIKE @like)
                    ORDER BY IdDetalleVenta DESC;", cn);

                cmd.Parameters.AddWithValue("@filtro", filtro);
                cmd.Parameters.AddWithValue("@like", "%" + filtro + "%");

                using (var dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        lista.Add(new DetalleVenta
                        {
                            IdDetalleVenta = Convert.ToInt32(dr["IdDetalleVenta"]),
                            IdVenta = Convert.ToInt32(dr["IdVenta"]),
                            IdMaterial = Convert.ToInt32(dr["IdMaterial"]),
                            Cantidad = Convert.ToInt32(dr["Cantidad"]),
                            PrecioUnitario = Convert.ToDecimal(dr["PrecioUnitario"]),
                            Descuento = Convert.ToDecimal(dr["Descuento"]),
                            Impuesto = Convert.ToDecimal(dr["Impuesto"]),
                            Total = Convert.ToDecimal(dr["Total"]),
                            Estado = Convert.ToBoolean(dr["Estado"]),
                            UsuarioAuditoria = dr["UsuarioAuditoria"] == DBNull.Value
                                ? null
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

        public List<DetalleVenta> ListarPorVenta(int idVenta)
        {
            var lista = new List<DetalleVenta>();

            try
            {
                var cn = conexion.MtdAbrirConexion();
                var cmd = new SqlCommand(@"
                    SELECT IdDetalleVenta,
                           IdVenta,
                           IdMaterial,
                           Cantidad,
                           PrecioUnitario,
                           Descuento,
                           Impuesto,
                           Total,
                           Estado,
                           UsuarioAuditoria,
                           FechaAuditoria
                    FROM DetalleVentas
                    WHERE IdVenta = @IdVenta
                    ORDER BY IdDetalleVenta DESC;", cn);

                cmd.Parameters.AddWithValue("@IdVenta", idVenta);

                using (var dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        lista.Add(new DetalleVenta
                        {
                            IdDetalleVenta = Convert.ToInt32(dr["IdDetalleVenta"]),
                            IdVenta = Convert.ToInt32(dr["IdVenta"]),
                            IdMaterial = Convert.ToInt32(dr["IdMaterial"]),
                            Cantidad = Convert.ToInt32(dr["Cantidad"]),
                            PrecioUnitario = Convert.ToDecimal(dr["PrecioUnitario"]),
                            Descuento = Convert.ToDecimal(dr["Descuento"]),
                            Impuesto = Convert.ToDecimal(dr["Impuesto"]),
                            Total = Convert.ToDecimal(dr["Total"]),
                            Estado = Convert.ToBoolean(dr["Estado"]),
                            UsuarioAuditoria = dr["UsuarioAuditoria"] == DBNull.Value
                                ? null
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

        public void Insertar(DetalleVenta d)
        {
            try
            {
                var cn = conexion.MtdAbrirConexion();
                var cmd = new SqlCommand(@"
                    INSERT INTO DetalleVentas
                        (IdVenta,
                         IdMaterial,
                         Cantidad,
                         PrecioUnitario,
                         Descuento,
                         Impuesto,
                         Total,
                         Estado,
                         UsuarioAuditoria,
                         FechaAuditoria)
                    VALUES
                        (@IdVenta,
                         @IdMaterial,
                         @Cantidad,
                         @PrecioUnitario,
                         @Descuento,
                         @Impuesto,
                         @Total,
                         @Estado,
                         @UsuarioAuditoria,
                         @FechaAuditoria);", cn);

                cmd.Parameters.AddWithValue("@IdVenta", d.IdVenta);
                cmd.Parameters.AddWithValue("@IdMaterial", d.IdMaterial);
                cmd.Parameters.AddWithValue("@Cantidad", d.Cantidad);
                cmd.Parameters.AddWithValue("@PrecioUnitario", d.PrecioUnitario);
                cmd.Parameters.AddWithValue("@Descuento", d.Descuento);
                cmd.Parameters.AddWithValue("@Impuesto", d.Impuesto);
                cmd.Parameters.AddWithValue("@Total", d.Total);
                cmd.Parameters.AddWithValue("@Estado", d.Estado);
                cmd.Parameters.AddWithValue("@UsuarioAuditoria",
                    (object)(d.UsuarioAuditoria ?? (string)null) ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@FechaAuditoria",
                    d.FechaAuditoria == default ? DateTime.Now : d.FechaAuditoria);

                cmd.ExecuteNonQuery();
            }
            finally
            {
                conexion.MtdCerrarConexion();
            }
        }

        public void Actualizar(DetalleVenta d)
        {
            try
            {
                var cn = conexion.MtdAbrirConexion();
                var cmd = new SqlCommand(@"
                    UPDATE DetalleVentas SET
                        IdVenta = @IdVenta,
                        IdMaterial = @IdMaterial,
                        Cantidad = @Cantidad,
                        PrecioUnitario = @PrecioUnitario,
                        Descuento = @Descuento,
                        Impuesto = @Impuesto,
                        Total = @Total,
                        Estado = @Estado,
                        UsuarioAuditoria = @UsuarioAuditoria,
                        FechaAuditoria = @FechaAuditoria
                    WHERE IdDetalleVenta = @IdDetalleVenta;", cn);

                cmd.Parameters.AddWithValue("@IdDetalleVenta", d.IdDetalleVenta);
                cmd.Parameters.AddWithValue("@IdVenta", d.IdVenta);
                cmd.Parameters.AddWithValue("@IdMaterial", d.IdMaterial);
                cmd.Parameters.AddWithValue("@Cantidad", d.Cantidad);
                cmd.Parameters.AddWithValue("@PrecioUnitario", d.PrecioUnitario);
                cmd.Parameters.AddWithValue("@Descuento", d.Descuento);
                cmd.Parameters.AddWithValue("@Impuesto", d.Impuesto);
                cmd.Parameters.AddWithValue("@Total", d.Total);
                cmd.Parameters.AddWithValue("@Estado", d.Estado);
                cmd.Parameters.AddWithValue("@UsuarioAuditoria",
                    (object)(d.UsuarioAuditoria ?? (string)null) ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@FechaAuditoria",
                    d.FechaAuditoria == default ? DateTime.Now : d.FechaAuditoria);

                cmd.ExecuteNonQuery();
            }
            finally
            {
                conexion.MtdCerrarConexion();
            }
        }

        public void Eliminar(int idDetalleVenta)
        {
            try
            {
                var cn = conexion.MtdAbrirConexion();
                var cmd = new SqlCommand(
                    "DELETE FROM DetalleVentas WHERE IdDetalleVenta=@Id;",
                    cn
                );
                cmd.Parameters.AddWithValue("@Id", idDetalleVenta);
                cmd.ExecuteNonQuery();
            }
            finally
            {
                conexion.MtdCerrarConexion();
            }
        }

        public void EliminarPorVenta(int idVenta)
        {
            try
            {
                var cn = conexion.MtdAbrirConexion();
                var cmd = new SqlCommand(
                    "DELETE FROM DetalleVentas WHERE IdVenta=@IdVenta;",
                    cn
                );
                cmd.Parameters.AddWithValue("@IdVenta", idVenta);
                cmd.ExecuteNonQuery();
            }
            finally
            {
                conexion.MtdCerrarConexion();
            }
        }
    }
}
