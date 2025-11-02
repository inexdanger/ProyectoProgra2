using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using Entidades;

namespace Datos
{
    public class InventarioDatos
    {
        private readonly Conexion conexion = new Conexion();

        private static DateTime SafeSqlDate(DateTime dt)
        {
            var min = new DateTime(1753, 1, 1);
            return dt < min ? DateTime.Now : dt;
        }
        public List<Inventario> Listar()
        {
            return Listar(string.Empty);
        }

        public List<Inventario> Listar(string filtro)
        {
            var lista = new List<Inventario>();
            SqlConnection cn = null;

            try
            {
                if (filtro == null) filtro = string.Empty;

                cn = conexion.MtdAbrirConexion();

                var cmd = new SqlCommand(@"
                    SELECT IdInventario, IdSucursal, IdMaterial, Cantidad, FechaUltimaActualizacion, StockMinimo,
                           Estado, UsuarioAuditoria, FechaAuditoria
                    FROM Inventarios
                    WHERE (@filtro = ''
                        OR CAST(IdInventario AS NVARCHAR(20)) LIKE @like
                        OR CAST(IdSucursal AS NVARCHAR(20)) LIKE @like
                        OR CAST(IdMaterial AS NVARCHAR(20)) LIKE @like)
                    ORDER BY IdInventario DESC;", cn);

                cmd.Parameters.AddWithValue("@filtro", filtro);
                cmd.Parameters.AddWithValue("@like", "%" + filtro + "%");

                using (var dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        var i = new Inventario
                        {
                            IdInventario = Convert.ToInt32(dr["IdInventario"]),
                            IdSucursal = Convert.ToInt32(dr["IdSucursal"]),
                            IdMaterial = Convert.ToInt32(dr["IdMaterial"]),
                            Cantidad = dr["Cantidad"] == DBNull.Value ? 0 : Convert.ToInt32(dr["Cantidad"]),
                            FechaUltimaActualizacion = dr["FechaUltimaActualizacion"] == DBNull.Value
                                ? DateTime.Now
                                : Convert.ToDateTime(dr["FechaUltimaActualizacion"]),
                            StockMinimo = dr["StockMinimo"] == DBNull.Value ? 0 : Convert.ToInt32(dr["StockMinimo"]),
                            Estado = dr["Estado"] != DBNull.Value && Convert.ToBoolean(dr["Estado"]),
                            UsuarioAuditoria = dr["UsuarioAuditoria"] == DBNull.Value
                                ? null
                                : dr["UsuarioAuditoria"].ToString(),
                            FechaAuditoria = dr["FechaAuditoria"] == DBNull.Value
                                ? DateTime.Now
                                : Convert.ToDateTime(dr["FechaAuditoria"])
                        };
                        lista.Add(i);
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al listar inventarios: " + ex.Message);
            }
            finally
            {
                conexion.MtdCerrarConexion();
            }

            return lista;
        }

        public void Insertar(Inventario i)
        {
            SqlConnection cn = null;
            try
            {
                cn = conexion.MtdAbrirConexion();

                var cmd = new SqlCommand(@"
                    INSERT INTO Inventarios
                        (IdSucursal, IdMaterial, Cantidad, FechaUltimaActualizacion, StockMinimo,
                         Estado, UsuarioAuditoria, FechaAuditoria)
                    VALUES
                        (@IdSucursal, @IdMaterial, @Cantidad, @FechaUltimaActualizacion, @StockMinimo,
                         @Estado, @UsuarioAuditoria, @FechaAuditoria);", cn);

                cmd.Parameters.AddWithValue("@IdSucursal", i.IdSucursal);
                cmd.Parameters.AddWithValue("@IdMaterial", i.IdMaterial);
                cmd.Parameters.AddWithValue("@Cantidad", i.Cantidad);
                cmd.Parameters.AddWithValue("@FechaUltimaActualizacion", SafeSqlDate(i.FechaUltimaActualizacion));
                cmd.Parameters.AddWithValue("@StockMinimo", i.StockMinimo);
                cmd.Parameters.AddWithValue("@Estado", i.Estado);
                cmd.Parameters.AddWithValue("@UsuarioAuditoria", (object)i.UsuarioAuditoria ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@FechaAuditoria", SafeSqlDate(i.FechaAuditoria));

                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw new Exception("Error al insertar inventario: " + ex.Message);
            }
            finally
            {
                conexion.MtdCerrarConexion();
            }
        }

        public void Actualizar(Inventario i)
        {
            SqlConnection cn = null;
            try
            {
                cn = conexion.MtdAbrirConexion();

                var cmd = new SqlCommand(@"
                    UPDATE Inventarios SET
                        IdSucursal=@IdSucursal,
                        IdMaterial=@IdMaterial,
                        Cantidad=@Cantidad,
                        FechaUltimaActualizacion=@FechaUltimaActualizacion,
                        StockMinimo=@StockMinimo,
                        Estado=@Estado,
                        UsuarioAuditoria=@UsuarioAuditoria,
                        FechaAuditoria=@FechaAuditoria
                    WHERE IdInventario=@IdInventario;", cn);

                cmd.Parameters.AddWithValue("@IdInventario", i.IdInventario);
                cmd.Parameters.AddWithValue("@IdSucursal", i.IdSucursal);
                cmd.Parameters.AddWithValue("@IdMaterial", i.IdMaterial);
                cmd.Parameters.AddWithValue("@Cantidad", i.Cantidad);
                cmd.Parameters.AddWithValue("@FechaUltimaActualizacion", SafeSqlDate(i.FechaUltimaActualizacion));
                cmd.Parameters.AddWithValue("@StockMinimo", i.StockMinimo);
                cmd.Parameters.AddWithValue("@Estado", i.Estado);
                cmd.Parameters.AddWithValue("@UsuarioAuditoria", (object)i.UsuarioAuditoria ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@FechaAuditoria", SafeSqlDate(i.FechaAuditoria));

                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw new Exception("Error al actualizar inventario: " + ex.Message);
            }
            finally
            {
                conexion.MtdCerrarConexion();
            }
        }

        public void Eliminar(int idInventario)
        {
            SqlConnection cn = null;
            try
            {
                cn = conexion.MtdAbrirConexion();

                var cmd = new SqlCommand("DELETE FROM Inventarios WHERE IdInventario=@Id;", cn);
                cmd.Parameters.AddWithValue("@Id", idInventario);
                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw new Exception("Error al eliminar inventario: " + ex.Message);
            }
            finally
            {
                conexion.MtdCerrarConexion();
            }
        }
    }
}
