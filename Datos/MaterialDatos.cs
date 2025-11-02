using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using Entidades;

namespace Datos
{
    public class MaterialDatos
    {
        private static DateTime SafeSqlDate(DateTime dt)
        {
            var min = new DateTime(1753, 1, 1);
            return dt < min ? DateTime.Now : dt;
        }

        public List<Material> Listar(string filtro = "")
        {
            var lista = new List<Material>();
            var cnx = new Conexion();
            SqlConnection cn = null;

            try
            {
                cn = cnx.MtdAbrirConexion();
                if (filtro == null) filtro = string.Empty;

                var cmd = new SqlCommand(@"
                    SELECT IdMaterial, IdDistribuidor, CodigoBarra, Nombre, Precio, Stock, Categoria, Estado, UsuarioAuditoria, FechaAuditoria
                    FROM Materiales
                    WHERE (@filtro = ''
                        OR Nombre LIKE @like
                        OR CodigoBarra LIKE @like
                        OR CAST(IdMaterial AS NVARCHAR(20)) LIKE @like)
                    ORDER BY IdMaterial DESC;", cn);

                cmd.Parameters.AddWithValue("@filtro", filtro);
                cmd.Parameters.AddWithValue("@like", "%" + filtro + "%");

                using (var dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        lista.Add(new Material
                        {
                            IdMaterial = Convert.ToInt32(dr["IdMaterial"]),
                            IdDistribuidor = dr["IdDistribuidor"] == DBNull.Value ? 0 : Convert.ToInt32(dr["IdDistribuidor"]),
                            CodigoBarra = dr["CodigoBarra"] == DBNull.Value ? null : dr["CodigoBarra"].ToString(),
                            Nombre = dr["Nombre"] == DBNull.Value ? null : dr["Nombre"].ToString(),
                            Precio = dr["Precio"] == DBNull.Value ? 0m : Convert.ToDecimal(dr["Precio"]),
                            Stock = dr["Stock"] == DBNull.Value ? 0 : Convert.ToInt32(dr["Stock"]),
                            Categoria = dr["Categoria"] == DBNull.Value ? null : dr["Categoria"].ToString(),
                            Estado = dr["Estado"] != DBNull.Value && Convert.ToBoolean(dr["Estado"]),
                            UsuarioAuditoria = dr["UsuarioAuditoria"] == DBNull.Value ? null : dr["UsuarioAuditoria"].ToString(),
                            FechaAuditoria = dr["FechaAuditoria"] == DBNull.Value ? DateTime.Now : Convert.ToDateTime(dr["FechaAuditoria"]),
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al listar materiales: " + ex.Message);
            }
            finally
            {
                cnx.MtdCerrarConexion();
            }

            return lista;
        }

        public void Insertar(Material m)
        {
            var cnx = new Conexion();
            SqlConnection cn = null;

            try
            {
                cn = cnx.MtdAbrirConexion();

                var cmd = new SqlCommand(@"
                    INSERT INTO Materiales
                        (IdDistribuidor, CodigoBarra, Nombre, Precio, Stock, Categoria, Estado, UsuarioAuditoria, FechaAuditoria)
                    VALUES
                        (@IdDistribuidor, @CodigoBarra, @Nombre, @Precio, @Stock, @Categoria, @Estado, @UsuarioAuditoria, @FechaAuditoria);", cn);

                cmd.Parameters.AddWithValue("@IdDistribuidor", m.IdDistribuidor);
                cmd.Parameters.AddWithValue("@CodigoBarra", (object)m.CodigoBarra ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Nombre", (object)m.Nombre ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Precio", m.Precio);
                cmd.Parameters.AddWithValue("@Stock", m.Stock);
                cmd.Parameters.AddWithValue("@Categoria", (object)m.Categoria ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Estado", m.Estado);
                cmd.Parameters.AddWithValue("@UsuarioAuditoria", (object)m.UsuarioAuditoria ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@FechaAuditoria", SafeSqlDate(m.FechaAuditoria));

                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw new Exception("Error al insertar material: " + ex.Message);
            }
            finally
            {
                cnx.MtdCerrarConexion();
            }
        }

        public void Actualizar(Material m)
        {
            var cnx = new Conexion();
            SqlConnection cn = null;

            try
            {
                cn = cnx.MtdAbrirConexion();

                var cmd = new SqlCommand(@"
                    UPDATE Materiales SET
                        IdDistribuidor=@IdDistribuidor,
                        CodigoBarra=@CodigoBarra,
                        Nombre=@Nombre,
                        Precio=@Precio,
                        Stock=@Stock,
                        Categoria=@Categoria,
                        Estado=@Estado,
                        UsuarioAuditoria=@UsuarioAuditoria,
                        FechaAuditoria=@FechaAuditoria
                    WHERE IdMaterial=@IdMaterial;", cn);

                cmd.Parameters.AddWithValue("@IdMaterial", m.IdMaterial);
                cmd.Parameters.AddWithValue("@IdDistribuidor", m.IdDistribuidor);
                cmd.Parameters.AddWithValue("@CodigoBarra", (object)m.CodigoBarra ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Nombre", (object)m.Nombre ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Precio", m.Precio);
                cmd.Parameters.AddWithValue("@Stock", m.Stock);
                cmd.Parameters.AddWithValue("@Categoria", (object)m.Categoria ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Estado", m.Estado);
                cmd.Parameters.AddWithValue("@UsuarioAuditoria", (object)m.UsuarioAuditoria ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@FechaAuditoria", SafeSqlDate(m.FechaAuditoria));

                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw new Exception("Error al actualizar material: " + ex.Message);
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
                var cmd = new SqlCommand("DELETE FROM Materiales WHERE IdMaterial=@id;", cn);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw new Exception("Error al eliminar material: " + ex.Message);
            }
            finally
            {
                cnx.MtdCerrarConexion();
            }
        }
    }
}
