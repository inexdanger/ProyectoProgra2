using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using Entidades;

namespace Datos
{
    public class VentaDatos
    {
        private readonly Conexion conexion = new Conexion();

        private static DateTime SafeSqlDate(DateTime dt)
        {
            var min = new DateTime(1753, 1, 1);
            return dt < min ? min : dt;
        }

        public List<Venta> Listar(string filtro)
        {
            var lista = new List<Venta>();
            SqlConnection cn = null;

            try
            {
                if (filtro == null) filtro = string.Empty;

                cn = conexion.MtdAbrirConexion();
                var cmd = new SqlCommand(@"
                    SELECT IdVenta, IdCliente, IdSucursal, FechaVenta, TotalVenta, MetodoPago,
                           Estado, UsuarioAuditoria, FechaAuditoria
                    FROM Ventas
                    WHERE (@filtro = '' 
                           OR MetodoPago LIKE @like
                           OR CAST(IdVenta AS NVARCHAR(20)) LIKE @like
                           OR CAST(IdCliente AS NVARCHAR(20)) LIKE @like)
                    ORDER BY IdVenta DESC;", cn);

                cmd.Parameters.AddWithValue("@filtro", filtro);
                cmd.Parameters.AddWithValue("@like", "%" + filtro + "%");

                using (var dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        lista.Add(new Venta
                        {
                            IdVenta = Convert.ToInt32(dr["IdVenta"]),
                            IdCliente = Convert.ToInt32(dr["IdCliente"]),
                            IdSucursal = Convert.ToInt32(dr["IdSucursal"]),
                            FechaVenta = Convert.ToDateTime(dr["FechaVenta"]),
                            TotalVenta = Convert.ToDecimal(dr["TotalVenta"]),
                            MetodoPago = dr["MetodoPago"] == DBNull.Value ? null : dr["MetodoPago"].ToString(),
                            Estado = Convert.ToBoolean(dr["Estado"]),
                            UsuarioAuditoria = dr["UsuarioAuditoria"] == DBNull.Value ? null : dr["UsuarioAuditoria"].ToString(),
                            FechaAuditoria = Convert.ToDateTime(dr["FechaAuditoria"])
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al listar ventas: " + ex.Message);
            }
            finally
            {
                conexion.MtdCerrarConexion();
            }

            return lista;
        }

        public void Insertar(Venta v)
        {
            SqlConnection cn = null;
            try
            {
                cn = conexion.MtdAbrirConexion();
                var cmd = new SqlCommand(@"
                    INSERT INTO Ventas
                        (IdCliente, IdSucursal, FechaVenta, TotalVenta, MetodoPago, Estado, UsuarioAuditoria, FechaAuditoria)
                    VALUES
                        (@IdCliente, @IdSucursal, @FechaVenta, @TotalVenta, @MetodoPago, @Estado, @UsuarioAuditoria, @FechaAuditoria);", cn);

                cmd.Parameters.AddWithValue("@IdCliente", v.IdCliente);
                cmd.Parameters.AddWithValue("@IdSucursal", v.IdSucursal);
                cmd.Parameters.AddWithValue("@FechaVenta", SafeSqlDate(v.FechaVenta));
                cmd.Parameters.AddWithValue("@TotalVenta", v.TotalVenta);
                cmd.Parameters.AddWithValue("@MetodoPago", (object)v.MetodoPago ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Estado", v.Estado);
                cmd.Parameters.AddWithValue("@UsuarioAuditoria", (object)v.UsuarioAuditoria ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@FechaAuditoria", SafeSqlDate(v.FechaAuditoria));

                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw new Exception("Error al insertar venta: " + ex.Message);
            }
            finally
            {
                conexion.MtdCerrarConexion();
            }
        }

        public void Actualizar(Venta v)
        {
            SqlConnection cn = null;
            try
            {
                cn = conexion.MtdAbrirConexion();
                var cmd = new SqlCommand(@"
                    UPDATE Ventas SET
                        IdCliente=@IdCliente,
                        IdSucursal=@IdSucursal,
                        FechaVenta=@FechaVenta,
                        TotalVenta=@TotalVenta,
                        MetodoPago=@MetodoPago,
                        Estado=@Estado,
                        UsuarioAuditoria=@UsuarioAuditoria,
                        FechaAuditoria=@FechaAuditoria
                    WHERE IdVenta=@IdVenta;", cn);

                cmd.Parameters.AddWithValue("@IdVenta", v.IdVenta);
                cmd.Parameters.AddWithValue("@IdCliente", v.IdCliente);
                cmd.Parameters.AddWithValue("@IdSucursal", v.IdSucursal);
                cmd.Parameters.AddWithValue("@FechaVenta", SafeSqlDate(v.FechaVenta));
                cmd.Parameters.AddWithValue("@TotalVenta", v.TotalVenta);
                cmd.Parameters.AddWithValue("@MetodoPago", (object)v.MetodoPago ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Estado", v.Estado);
                cmd.Parameters.AddWithValue("@UsuarioAuditoria", (object)v.UsuarioAuditoria ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@FechaAuditoria", SafeSqlDate(v.FechaAuditoria));

                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw new Exception("Error al actualizar venta: " + ex.Message);
            }
            finally
            {
                conexion.MtdCerrarConexion();
            }
        }

        public void Eliminar(int idVenta)
        {
            SqlConnection cn = null;
            try
            {
                cn = conexion.MtdAbrirConexion();

                var cmd = new SqlCommand("DELETE FROM Ventas WHERE IdVenta=@Id;", cn);
                cmd.Parameters.AddWithValue("@Id", idVenta);
                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw new Exception("Error al eliminar venta: " + ex.Message);
            }
            finally
            {
                conexion.MtdCerrarConexion();
            }
        }

        public decimal CalcularTotal(int idVenta)
        {
            SqlConnection cn = null;
            try
            {
                cn = conexion.MtdAbrirConexion();
                var cmd = new SqlCommand(@"
                    SELECT ISNULL(SUM(Total), 0)
                    FROM DetalleVentas
                    WHERE IdVenta=@IdVenta;", cn);

                cmd.Parameters.AddWithValue("@IdVenta", idVenta);

                var result = cmd.ExecuteScalar();
                return Convert.ToDecimal(result);
            }
            finally
            {
                conexion.MtdCerrarConexion();
            }
        }

        public void ActualizarTotalVenta(int idVenta, decimal nuevoTotal, string usuarioAuditoria)
        {
            SqlConnection cn = null;
            try
            {
                cn = conexion.MtdAbrirConexion();
                var cmd = new SqlCommand(@"
                    UPDATE Ventas
                    SET TotalVenta=@TotalVenta,
                        UsuarioAuditoria=@UsuarioAuditoria,
                        FechaAuditoria=GETDATE()
                    WHERE IdVenta=@IdVenta;", cn);

                cmd.Parameters.AddWithValue("@IdVenta", idVenta);
                cmd.Parameters.AddWithValue("@TotalVenta", nuevoTotal);
                cmd.Parameters.AddWithValue("@UsuarioAuditoria", (object)usuarioAuditoria ?? DBNull.Value);

                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw new Exception("Error al actualizar total de la venta: " + ex.Message);
            }
            finally
            {
                conexion.MtdCerrarConexion();
            }
        }

        public decimal RecalcularYActualizarTotal(int idVenta, string usuarioAuditoria)
        {
            var total = CalcularTotal(idVenta);
            ActualizarTotalVenta(idVenta, total, usuarioAuditoria);
            return total;
        }
    }
}
