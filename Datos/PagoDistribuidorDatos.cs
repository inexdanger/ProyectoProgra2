using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using Entidades;

namespace Datos
{
    public class PagoDistribuidorDatos
    {
        private readonly Conexion conexion = new Conexion();

        private static DateTime SafeSqlDate(DateTime dt)
        {
            var min = new DateTime(1753, 1, 1);
            return dt < min ? DateTime.Now : dt;
        }

        public List<PagoDistribuidor> Listar(string filtro)
        {
            var lista = new List<PagoDistribuidor>();
            SqlConnection cn = null;

            try
            {
                if (filtro == null) filtro = string.Empty;

                cn = conexion.MtdAbrirConexion();
                var cmd = new SqlCommand(@"
                    SELECT IdPagoDistribuidor, IdDistribuidor, FechaPago, Monto, MetodoPago, Referencia, 
                           Estado, UsuarioAuditoria, FechaAuditoria
                    FROM PagosDistribuidores
                    WHERE (@filtro = ''
                        OR Referencia LIKE @like
                        OR MetodoPago LIKE @like
                        OR CAST(IdPagoDistribuidor AS NVARCHAR(20)) LIKE @like
                        OR CAST(IdDistribuidor AS NVARCHAR(20)) LIKE @like)
                    ORDER BY IdPagoDistribuidor DESC;", cn);

                cmd.Parameters.AddWithValue("@filtro", filtro);
                cmd.Parameters.AddWithValue("@like", "%" + filtro + "%");

                using (var dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        var item = new PagoDistribuidor
                        {
                            IdPagoDistribuidor = Convert.ToInt32(dr["IdPagoDistribuidor"]),
                            IdDistribuidor = Convert.ToInt32(dr["IdDistribuidor"]),
                            FechaPago = dr["FechaPago"] == DBNull.Value ? DateTime.Today : Convert.ToDateTime(dr["FechaPago"]),
                            Monto = dr["Monto"] == DBNull.Value ? 0m : Convert.ToDecimal(dr["Monto"]),
                            MetodoPago = dr["MetodoPago"] == DBNull.Value ? null : dr["MetodoPago"].ToString(),
                            Referencia = dr["Referencia"] == DBNull.Value ? null : dr["Referencia"].ToString(),
                            Estado = dr["Estado"] != DBNull.Value && Convert.ToBoolean(dr["Estado"]),
                            UsuarioAuditoria = dr["UsuarioAuditoria"] == DBNull.Value ? null : dr["UsuarioAuditoria"].ToString(),
                            FechaAuditoria = dr["FechaAuditoria"] == DBNull.Value ? DateTime.Now : Convert.ToDateTime(dr["FechaAuditoria"])
                        };
                        lista.Add(item);
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al listar pagos de distribuidores: " + ex.Message);
            }
            finally
            {
                conexion.MtdCerrarConexion();
            }

            return lista;
        }

        public void Insertar(PagoDistribuidor p)
        {
            SqlConnection cn = null;
            try
            {
                cn = conexion.MtdAbrirConexion();
                var cmd = new SqlCommand(@"
                    INSERT INTO PagosDistribuidores
                        (IdDistribuidor, FechaPago, Monto, MetodoPago, Referencia,
                         Estado, UsuarioAuditoria, FechaAuditoria)
                    VALUES
                        (@IdDistribuidor, @FechaPago, @Monto, @MetodoPago, @Referencia,
                         @Estado, @UsuarioAuditoria, @FechaAuditoria);", cn);

                cmd.Parameters.AddWithValue("@IdDistribuidor", p.IdDistribuidor);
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
                throw new Exception("Error al insertar pago de distribuidor: " + ex.Message);
            }
            finally
            {
                conexion.MtdCerrarConexion();
            }
        }

        public void Actualizar(PagoDistribuidor p)
        {
            SqlConnection cn = null;
            try
            {
                cn = conexion.MtdAbrirConexion();
                var cmd = new SqlCommand(@"
                    UPDATE PagosDistribuidores SET
                        IdDistribuidor=@IdDistribuidor,
                        FechaPago=@FechaPago,
                        Monto=@Monto,
                        MetodoPago=@MetodoPago,
                        Referencia=@Referencia,
                        Estado=@Estado,
                        UsuarioAuditoria=@UsuarioAuditoria,
                        FechaAuditoria=@FechaAuditoria
                    WHERE IdPagoDistribuidor=@IdPagoDistribuidor;", cn);

                cmd.Parameters.AddWithValue("@IdPagoDistribuidor", p.IdPagoDistribuidor);
                cmd.Parameters.AddWithValue("@IdDistribuidor", p.IdDistribuidor);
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
                throw new Exception("Error al actualizar pago de distribuidor: " + ex.Message);
            }
            finally
            {
                conexion.MtdCerrarConexion();
            }
        }

        public void Eliminar(int idPagoDistribuidor)
        {
            SqlConnection cn = null;
            try
            {
                cn = conexion.MtdAbrirConexion();
                var cmd = new SqlCommand("DELETE FROM PagosDistribuidores WHERE IdPagoDistribuidor=@Id;", cn);
                cmd.Parameters.AddWithValue("@Id", idPagoDistribuidor);
                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw new Exception("Error al eliminar pago de distribuidor: " + ex.Message);
            }
            finally
            {
                conexion.MtdCerrarConexion();
            }
        }
    }
}
