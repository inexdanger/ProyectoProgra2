using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using Entidades;

namespace Datos
{
    public class ClienteDatos
    {
        private readonly Conexion conexion = new Conexion();

        public List<Cliente> Listar(string filtro = "")
        {
            var lista = new List<Cliente>();
            var cn = conexion.MtdAbrirConexion();

            try
            {
                var cmd = new SqlCommand(@"
                    SELECT IdCliente, Nombres, Nit, Telefono, Direccion, Departamento, TipoCliente,
                           Estado, UsuarioAuditoria, FechaAuditoria
                    FROM Clientes
                    WHERE (@filtro = ''
                        OR Nombres LIKE @like
                        OR Nit LIKE @like
                        OR Telefono LIKE @like
                        OR Direccion LIKE @like
                        OR Departamento LIKE @like
                        OR TipoCliente LIKE @like)
                    ORDER BY IdCliente DESC;", cn);

                cmd.Parameters.AddWithValue("@filtro", filtro ?? "");
                cmd.Parameters.AddWithValue("@like", "%" + (filtro ?? "") + "%");

                using (var dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        lista.Add(new Cliente
                        {
                            IdCliente = Convert.ToInt32(dr["IdCliente"]),
                            Nombres = dr["Nombres"].ToString(),
                            Nit = dr["Nit"] == DBNull.Value ? null : dr["Nit"].ToString(),
                            Telefono = dr["Telefono"] == DBNull.Value ? null : dr["Telefono"].ToString(),
                            Direccion = dr["Direccion"] == DBNull.Value ? null : dr["Direccion"].ToString(),
                            Departamento = dr["Departamento"] == DBNull.Value ? null : dr["Departamento"].ToString(),
                            TipoCliente = dr["TipoCliente"] == DBNull.Value ? null : dr["TipoCliente"].ToString(),
                            Estado = Convert.ToBoolean(dr["Estado"]),
                            UsuarioAuditoria = dr["UsuarioAuditoria"] == DBNull.Value ? null : dr["UsuarioAuditoria"].ToString(),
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

        public void Insertar(Cliente c)
        {
            var cn = conexion.MtdAbrirConexion();

            try
            {
                var cmd = new SqlCommand(@"
                    INSERT INTO Clientes
                        (Nombres, Nit, Telefono, Direccion, Departamento, TipoCliente,
                         Estado, UsuarioAuditoria, FechaAuditoria)
                    VALUES
                        (@Nombres, @Nit, @Telefono, @Direccion, @Departamento, @TipoCliente,
                         @Estado, @UsuarioAuditoria, @FechaAuditoria);", cn);

                 cmd.Parameters.AddWithValue("@Nombres", string.IsNullOrWhiteSpace(c.Nombres) ? throw new ArgumentException("El nombre es obligatorio.") : c.Nombres);

                cmd.Parameters.AddWithValue("@Nit", (object)c.Nit ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Telefono", (object)c.Telefono ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Direccion", (object)c.Direccion ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Departamento", (object)c.Departamento ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@TipoCliente", (object)c.TipoCliente ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Estado", c.Estado);
                cmd.Parameters.AddWithValue("@UsuarioAuditoria", string.IsNullOrEmpty(c.UsuarioAuditoria) ? Environment.UserName : c.UsuarioAuditoria);
                cmd.Parameters.AddWithValue("@FechaAuditoria", c.FechaAuditoria == default ? DateTime.Now : c.FechaAuditoria);

                cmd.ExecuteNonQuery();
            }
            finally
            {
                conexion.MtdCerrarConexion();
            }
        }

        public void Actualizar(Cliente c)
        {
            var cn = conexion.MtdAbrirConexion();

            try
            {
                var cmd = new SqlCommand(@"
                    UPDATE Clientes SET
                        Nombres=@Nombres,
                        Nit=@Nit,
                        Telefono=@Telefono,
                        Direccion=@Direccion,
                        Departamento=@Departamento,
                        TipoCliente=@TipoCliente,
                        Estado=@Estado,
                        UsuarioAuditoria=@UsuarioAuditoria,
                        FechaAuditoria=@FechaAuditoria
                    WHERE IdCliente=@IdCliente;", cn);

                cmd.Parameters.AddWithValue("@IdCliente", c.IdCliente);
                cmd.Parameters.AddWithValue("@Nombres", string.IsNullOrWhiteSpace(c.Nombres) ? throw new ArgumentException("El nombre es obligatorio.") : c.Nombres);
                cmd.Parameters.AddWithValue("@Nit", (object)c.Nit ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Telefono", (object)c.Telefono ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Direccion", (object)c.Direccion ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Departamento", (object)c.Departamento ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@TipoCliente", (object)c.TipoCliente ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Estado", c.Estado);
                cmd.Parameters.AddWithValue("@UsuarioAuditoria", string.IsNullOrEmpty(c.UsuarioAuditoria) ? Environment.UserName : c.UsuarioAuditoria);
                cmd.Parameters.AddWithValue("@FechaAuditoria", c.FechaAuditoria == default ? DateTime.Now : c.FechaAuditoria);

                cmd.ExecuteNonQuery();
            }
            finally
            {
                conexion.MtdCerrarConexion();
            }
        }

        public void Eliminar(int idCliente)
        {
            var cn = conexion.MtdAbrirConexion();

            try
            {
                var cmd = new SqlCommand("DELETE FROM Clientes WHERE IdCliente=@Id;", cn);
                cmd.Parameters.AddWithValue("@Id", idCliente);
                cmd.ExecuteNonQuery();
            }
            finally
            {
                conexion.MtdCerrarConexion();
            }
        }
    }
}
