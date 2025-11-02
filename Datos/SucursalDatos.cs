using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using Entidades;

namespace Datos
{
    public class SucursalDatos
    {
        public List<Sucursal> Listar(string filtro = "")
        {
            var lista = new List<Sucursal>();
            var cn = new Conexion();
            try
            {
                var cmd = new SqlCommand(@"
                    SELECT IdSucursal,
                           NombreSucursal,
                           Direccion,
                           Telefono,
                           Correo,
                           CodigoPostal,
                           Estado,
                           UsuarioAuditoria,
                           FechaAuditoria
                    FROM Sucursales
                    WHERE (@filtro = '' OR NombreSucursal LIKE @like OR CAST(IdSucursal AS NVARCHAR(20)) LIKE @like)
                    ORDER BY IdSucursal DESC;
                ", cn.MtdAbrirConexion());

                if (filtro == null) filtro = "";
                cmd.Parameters.AddWithValue("@filtro", filtro);
                cmd.Parameters.AddWithValue("@like", "%" + filtro + "%");

                using (var dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        lista.Add(new Sucursal
                        {
                            IdSucursal = Convert.ToInt32(dr["IdSucursal"]),
                            NombreSucursal = dr["NombreSucursal"] == DBNull.Value ? null : dr["NombreSucursal"].ToString(),
                            Direccion = dr["Direccion"] == DBNull.Value ? null : dr["Direccion"].ToString(),
                            Telefono = dr["Telefono"] == DBNull.Value ? null : dr["Telefono"].ToString(),
                            Correo = dr["Correo"] == DBNull.Value ? null : dr["Correo"].ToString(),
                            CodigoPostal = dr["CodigoPostal"] == DBNull.Value ? null : dr["CodigoPostal"].ToString(),
                            Estado = dr["Estado"] != DBNull.Value && Convert.ToBoolean(dr["Estado"]),
                            UsuarioAuditoria = dr["UsuarioAuditoria"] == DBNull.Value ? null : dr["UsuarioAuditoria"].ToString(),
                            FechaAuditoria = dr["FechaAuditoria"] == DBNull.Value
                                ? DateTime.Now
                                : Convert.ToDateTime(dr["FechaAuditoria"])
                        });
                    }
                }
            }
            finally
            {
                cn.MtdCerrarConexion();
            }

            return lista;
        }

        public void Insertar(Sucursal s)
        {
            var cn = new Conexion();
            try
            {
                var cmd = new SqlCommand(@"
                    INSERT INTO Sucursales
                        (NombreSucursal, Direccion, Telefono, Correo, CodigoPostal, Estado, UsuarioAuditoria, FechaAuditoria)
                    VALUES
                        (@NombreSucursal, @Direccion, @Telefono, @Correo, @CodigoPostal, @Estado, @UsuarioAuditoria, @FechaAuditoria);
                ", cn.MtdAbrirConexion());

                cmd.Parameters.AddWithValue("@NombreSucursal", (object)s.NombreSucursal ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Direccion", (object)s.Direccion ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Telefono", (object)s.Telefono ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Correo", (object)s.Correo ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@CodigoPostal", (object)s.CodigoPostal ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Estado", s.Estado);
                cmd.Parameters.AddWithValue("@UsuarioAuditoria", (object)s.UsuarioAuditoria ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@FechaAuditoria", s.FechaAuditoria);

                cmd.ExecuteNonQuery();
            }
            finally
            {
                cn.MtdCerrarConexion();
            }
        }

        public void Actualizar(Sucursal s)
        {
            var cn = new Conexion();
            try
            {
                var cmd = new SqlCommand(@"
                    UPDATE Sucursales SET
                        NombreSucursal=@NombreSucursal,
                        Direccion=@Direccion,
                        Telefono=@Telefono,
                        Correo=@Correo,
                        CodigoPostal=@CodigoPostal,
                        Estado=@Estado,
                        UsuarioAuditoria=@UsuarioAuditoria,
                        FechaAuditoria=@FechaAuditoria
                    WHERE IdSucursal=@IdSucursal;
                ", cn.MtdAbrirConexion());

                cmd.Parameters.AddWithValue("@IdSucursal", s.IdSucursal);
                cmd.Parameters.AddWithValue("@NombreSucursal", (object)s.NombreSucursal ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Direccion", (object)s.Direccion ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Telefono", (object)s.Telefono ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Correo", (object)s.Correo ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@CodigoPostal", (object)s.CodigoPostal ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Estado", s.Estado);
                cmd.Parameters.AddWithValue("@UsuarioAuditoria", (object)s.UsuarioAuditoria ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@FechaAuditoria", s.FechaAuditoria);

                cmd.ExecuteNonQuery();
            }
            finally
            {
                cn.MtdCerrarConexion();
            }
        }

        public void Eliminar(int id)
        {
            var cn = new Conexion();
            try
            {
                var cmd = new SqlCommand(
                    "DELETE FROM Sucursales WHERE IdSucursal=@id;",
                    cn.MtdAbrirConexion()
                );
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
            }
            finally
            {
                cn.MtdCerrarConexion();
            }
        }
    }
}
