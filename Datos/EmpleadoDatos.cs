using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using Entidades;

namespace Datos
{
    public class EmpleadoDatos
    {
        private DateTime SafeSqlDate(DateTime dt)
        {
             var min = new DateTime(1753, 1, 1);
            if (dt < min) return DateTime.Now;
            return dt;
        }

        public List<Empleado> Listar(string filtro = "")
        {
            var lista = new List<Empleado>();
            var cnx = new Conexion();

            try
            {
                var cn = cnx.MtdAbrirConexion();

                if (filtro == null) filtro = "";

                var cmd = new SqlCommand(@"
                    SELECT IdEmpleado,
                           Nombres,
                           Telefono,
                           Correo,
                           Cargo,
                           SalarioBase,
                           FechaIngreso,
                           Estado,
                           UsuarioAuditoria,
                           FechaAuditoria
                    FROM Empleados
                    WHERE (@filtro = '')
                       OR (Nombres  LIKE @like
                        OR Telefono LIKE @like
                        OR Correo   LIKE @like
                        OR Cargo    LIKE @like)
                    ORDER BY IdEmpleado DESC;", cn);

                cmd.Parameters.AddWithValue("@filtro", filtro);
                cmd.Parameters.AddWithValue("@like", "%" + filtro + "%");

                using (var dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        lista.Add(new Empleado
                        {
                            IdEmpleado = Convert.ToInt32(dr["IdEmpleado"]),
                            Nombres = dr["Nombres"]?.ToString() ?? "",
                            Telefono = dr["Telefono"]?.ToString() ?? "",
                            Correo = dr["Correo"]?.ToString() ?? "",
                            Cargo = dr["Cargo"]?.ToString() ?? "",
                            SalarioBase = dr["SalarioBase"] == DBNull.Value ? 0m : Convert.ToDecimal(dr["SalarioBase"]),
                             FechaIngreso = dr["FechaIngreso"] == DBNull.Value
                                ? DateTime.Now.Date
                                : Convert.ToDateTime(dr["FechaIngreso"]),
                            Estado = dr["Estado"] != DBNull.Value && Convert.ToBoolean(dr["Estado"]),
                            UsuarioAuditoria = dr["UsuarioAuditoria"]?.ToString() ?? "",
                            FechaAuditoria = dr["FechaAuditoria"] == DBNull.Value
                                ? DateTime.Now
                                : Convert.ToDateTime(dr["FechaAuditoria"])
                        });
                    }
                }
            }
            finally
            {
                cnx.MtdCerrarConexion();
            }

            return lista;
        }

        public void Insertar(Empleado e)
        {
            var cnx = new Conexion();

            try
            {
                var cn = cnx.MtdAbrirConexion();

                var cmd = new SqlCommand(@"
                    INSERT INTO Empleados
                        (Nombres,
                         Telefono,
                         Correo,
                         Cargo,
                         SalarioBase,
                         FechaIngreso,
                         Estado,
                         UsuarioAuditoria,
                         FechaAuditoria)
                    VALUES
                        (@Nombres,
                         @Telefono,
                         @Correo,
                         @Cargo,
                         @SalarioBase,
                         @FechaIngreso,
                         @Estado,
                         @UsuarioAuditoria,
                         @FechaAuditoria);", cn);

                cmd.Parameters.AddWithValue("@Nombres", (object)e.Nombres ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Telefono", string.IsNullOrWhiteSpace(e.Telefono) ? (object)DBNull.Value : e.Telefono);
                cmd.Parameters.AddWithValue("@Correo", string.IsNullOrWhiteSpace(e.Correo) ? (object)DBNull.Value : e.Correo);
                cmd.Parameters.AddWithValue("@Cargo", string.IsNullOrWhiteSpace(e.Cargo) ? (object)DBNull.Value : e.Cargo);

                cmd.Parameters.AddWithValue("@SalarioBase", e.SalarioBase);

                 var ingreso = e.FechaIngreso.Date;
                cmd.Parameters.AddWithValue("@FechaIngreso", ingreso);

                cmd.Parameters.AddWithValue("@Estado", e.Estado);

                cmd.Parameters.AddWithValue("@UsuarioAuditoria",
                    string.IsNullOrWhiteSpace(e.UsuarioAuditoria)
                        ? (object)Environment.UserName
                        : e.UsuarioAuditoria ?? (object)DBNull.Value);

                cmd.Parameters.AddWithValue("@FechaAuditoria", SafeSqlDate(e.FechaAuditoria));

                cmd.ExecuteNonQuery();
            }
            finally
            {
                cnx.MtdCerrarConexion();
            }
        }

        public void Actualizar(Empleado e)
        {
            var cnx = new Conexion();

            try
            {
                var cn = cnx.MtdAbrirConexion();

                var cmd = new SqlCommand(@"
                    UPDATE Empleados SET
                        Nombres=@Nombres,
                        Telefono=@Telefono,
                        Correo=@Correo,
                        Cargo=@Cargo,
                        SalarioBase=@SalarioBase,
                        FechaIngreso=@FechaIngreso,
                        Estado=@Estado,
                        UsuarioAuditoria=@UsuarioAuditoria,
                        FechaAuditoria=@FechaAuditoria
                    WHERE IdEmpleado=@IdEmpleado;", cn);

                cmd.Parameters.AddWithValue("@IdEmpleado", e.IdEmpleado);

                cmd.Parameters.AddWithValue("@Nombres", (object)e.Nombres ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Telefono", string.IsNullOrWhiteSpace(e.Telefono) ? (object)DBNull.Value : e.Telefono);
                cmd.Parameters.AddWithValue("@Correo", string.IsNullOrWhiteSpace(e.Correo) ? (object)DBNull.Value : e.Correo);
                cmd.Parameters.AddWithValue("@Cargo", string.IsNullOrWhiteSpace(e.Cargo) ? (object)DBNull.Value : e.Cargo);

                cmd.Parameters.AddWithValue("@SalarioBase", e.SalarioBase);

                var ingreso = e.FechaIngreso.Date;
                cmd.Parameters.AddWithValue("@FechaIngreso", ingreso);

                cmd.Parameters.AddWithValue("@Estado", e.Estado);

                cmd.Parameters.AddWithValue("@UsuarioAuditoria",
                    string.IsNullOrWhiteSpace(e.UsuarioAuditoria)
                        ? (object)Environment.UserName
                        : e.UsuarioAuditoria ?? (object)DBNull.Value);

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

            try
            {
                var cn = cnx.MtdAbrirConexion();
                var cmd = new SqlCommand("DELETE FROM Empleados WHERE IdEmpleado=@id;", cn);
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
