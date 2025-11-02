using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using Entidades;

namespace Datos
{
    public class PagoClienteDatos
    {
        private readonly Conexion conexion = new Conexion();

        private static DateTime SafeSqlDate(DateTime dt)
        {
            var min = new DateTime(1753, 1, 1);
            return dt < min ? DateTime.Now : dt;
        }

        public List<PagoCliente> Listar(string filtro)
        {
            var lista = new List<PagoCliente>();
            SqlConnection cn = null;

            try
            {
                if (filtro == null)
                    filtro = string.Empty;

                cn = conexion.MtdAbrirConexion();
                var cmd = new SqlCommand(@"
                    SELECT IdPagoCliente, IdVenta, FechaPago, Monto, MetodoPago, Referencia,
                           Estado, UsuarioAuditoria, FechaAuditoria
                    FROM PagosClientes
                    WHERE (@filtro = ''
                        OR Referencia LIKE @like
                        OR MetodoPago LIKE @like
                        OR CAST(IdPagoCliente AS NVARCHAR(20)) LIKE @like
                        OR CAST(IdVenta AS NVARCHAR(20)) LIKE @like)
                    ORDER BY IdPagoCliente DESC;", cn);

                cmd.Parameters.AddWithValue("@filtro", filtro);
                cmd.Parameters.AddWithValue("@like", "%" + filtro + "%");

                using (var dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        var p = new PagoCliente
                        {
                            IdPagoCliente = Convert.ToInt32(dr["IdPagoCliente"]),
                            IdVenta = Convert.ToInt32(dr["IdVenta"]),
                            FechaPago = dr["FechaPago"] == DBNull.Value
                                ? DateTime.Today
                                : Convert.ToDateTime(dr["FechaPago"]),
                            Monto = dr["Monto"] == DBNull.Value
                                ? 0m
                                : Convert.ToDecimal(dr["Monto"]),
                            MetodoPago = dr["MetodoPago"] == DBNull.Value
                                ? null
                                : dr["MetodoPago"].ToString(),
                            Referencia = dr["Referencia"] == DBNull.Value
                                ? null
                                : dr["Referencia"].ToString(),
                            Estado = dr["Estado"] != DBNull.Value && Convert.ToBoolean(dr["Estado"]),
                            UsuarioAuditoria = dr["UsuarioAuditoria"] == DBNull.Value
                                ? null
                                : dr["UsuarioAuditoria"].ToString(),
                            FechaAuditoria = dr["FechaAuditoria"] == DBNull.Value
                                ? DateTime.Now
                                : Convert.ToDateTime(dr["FechaAuditoria"]),
                        };
                        lista.Add(p);
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al listar pagos de clientes: " + ex.Message);
            }
            finally
            {
                conexion.MtdCerrarConexion();
            }

            return lista;
        }

        public void Insertar(PagoCliente p)
        {
            SqlConnection cn = null;
            try
            {
                cn = conexion.MtdAbrirConexion();
                var cmd = new SqlCommand(@"
                    INSERT INTO PagosClientes
                        (IdVenta, FechaPago, Monto, MetodoPago, Referencia,
                         Estado, UsuarioAuditoria, FechaAuditoria)
                    VALUES
                        (@IdVenta, @FechaPago, @Monto, @MetodoPago, @Referencia,
                         @Estado, @UsuarioAuditoria, @FechaAuditoria);", cn);

                cmd.Parameters.AddWithValue("@IdVenta", p.IdVenta);
                cmd.Parameters.AddWithValue("@FechaPago", SafeSqlDate(p.FechaPago));
                cmd.Parameters.AddWithValue("@Monto", p.Monto);
                cmd.Parameters.AddWithValue("@MetodoPago", (object)p.MetodoPago ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Referencia", (object)p.Referencia ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Estado", p.Estado);
                cmd.Parameters.AddWithValue("@UsuarioAuditoria", (object)p.UsuarioAuditoria ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@FechaAuditoria", SafeSqlDate(p.FechaAuditoria));

                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw new Exception("Error al insertar pago de cliente: " + ex.Message);
            }
            finally
            {
                conexion.MtdCerrarConexion();
            }
        }

        public void Actualizar(PagoCliente p)
        {
            SqlConnection cn = null;
            try
            {
                cn = conexion.MtdAbrirConexion();
                var cmd = new SqlCommand(@"
                    UPDATE PagosClientes SET
                        IdVenta=@IdVenta,
                        FechaPago=@FechaPago,
                        Monto=@Monto,
                        MetodoPago=@MetodoPago,
                        Referencia=@Referencia,
                        Estado=@Estado,
                        UsuarioAuditoria=@UsuarioAuditoria,
                        FechaAuditoria=@FechaAuditoria
                    WHERE IdPagoCliente=@IdPagoCliente;", cn);

                cmd.Parameters.AddWithValue("@IdPagoCliente", p.IdPagoCliente);
                cmd.Parameters.AddWithValue("@IdVenta", p.IdVenta);
                cmd.Parameters.AddWithValue("@FechaPago", SafeSqlDate(p.FechaPago));
                cmd.Parameters.AddWithValue("@Monto", p.Monto);
                cmd.Parameters.AddWithValue("@MetodoPago", (object)p.MetodoPago ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Referencia", (object)p.Referencia ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Estado", p.Estado);
                cmd.Parameters.AddWithValue("@UsuarioAuditoria", (object)p.UsuarioAuditoria ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@FechaAuditoria", SafeSqlDate(p.FechaAuditoria));

                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw new Exception("Error al actualizar pago de cliente: " + ex.Message);
            }
            finally
            {
                conexion.MtdCerrarConexion();
            }
        }

        public void Eliminar(int idPagoCliente)
        {
            SqlConnection cn = null;
            try
            {
                cn = conexion.MtdAbrirConexion();
                var cmd = new SqlCommand("DELETE FROM PagosClientes WHERE IdPagoCliente=@Id;", cn);
                cmd.Parameters.AddWithValue("@Id", idPagoCliente);
                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw new Exception("Error al eliminar pago de cliente: " + ex.Message);
            }
            finally
            {
                conexion.MtdCerrarConexion();
            }
        }
    }
}
