using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using Entidades;

namespace Datos
{
    public class PagoEmpleadoDatos
    {
        private static DateTime SafeSqlDate(DateTime dt)
        {
            var min = new DateTime(1753, 1, 1);
            return dt < min ? DateTime.Now : dt;
        }

        public List<PagoEmpleado> Listar(string filtro)
        {
            var lista = new List<PagoEmpleado>();
            var cnx = new Conexion();
            SqlConnection cn = null;

            try
            {
                if (filtro == null) filtro = string.Empty;
                cn = cnx.MtdAbrirConexion();

                var sql = @"
                    SELECT
                        IdPago      AS IdPagoEmpleado,
                        IdEmpleado  AS IdEmpleado,
                        Anio        AS Anio,
                        Mes         AS Mes,
                        SalarioBase AS SueldoBase,
                        HorasExtras AS HorasExtras,
                        Bonos       AS Bonificacion,
                        Descuentos  AS Descuento,
                        PagoTotal   AS TotalPago,
                        FechaPago   AS FechaPago,
                        MetodoPago  AS MetodoPago,
                        Estado      AS Estado,
                        UsuarioAuditoria AS UsuarioAuditoria,
                        FechaAuditoria   AS FechaAuditoria
                    FROM PagosEmpleados
                    WHERE (@filtro = ''
                        OR CAST(IdPago AS NVARCHAR(30)) LIKE @like
                        OR CAST(IdEmpleado AS NVARCHAR(30)) LIKE @like
                        OR MetodoPago LIKE @like)
                    ORDER BY IdPago DESC;";

                using (var cmd = new SqlCommand(sql, cn))
                {
                    cmd.Parameters.AddWithValue("@filtro", filtro);
                    cmd.Parameters.AddWithValue("@like", "%" + filtro + "%");

                    using (var dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            var p = new PagoEmpleado
                            {
                                IdPagoEmpleado = Convert.ToInt32(dr["IdPagoEmpleado"]),
                                IdEmpleado = Convert.ToInt32(dr["IdEmpleado"]),
                                Anio = Convert.ToInt32(dr["Anio"]),
                                Mes = Convert.ToInt32(dr["Mes"]),
                                SueldoBase = Convert.ToDecimal(dr["SueldoBase"]),
                                HorasExtras = Convert.ToInt32(dr["HorasExtras"]),
                                Bonificacion = Convert.ToDecimal(dr["Bonificacion"]),
                                Descuento = Convert.ToDecimal(dr["Descuento"]),
                                TotalPago = Convert.ToDecimal(dr["TotalPago"]),
                                FechaPago = Convert.ToDateTime(dr["FechaPago"]),
                                MetodoPago = dr["MetodoPago"] == DBNull.Value ? null : dr["MetodoPago"].ToString(),
                                Estado = Convert.ToBoolean(dr["Estado"]),
                                UsuarioAuditoria = dr["UsuarioAuditoria"] == DBNull.Value ? null : dr["UsuarioAuditoria"].ToString(),
                                FechaAuditoria = Convert.ToDateTime(dr["FechaAuditoria"])
                            };
                            lista.Add(p);
                        }
                    }
                }
            }
            finally
            {
                cnx.MtdCerrarConexion();
            }

            return lista;
        }

        public void Insertar(PagoEmpleado p)
        {
            var cnx = new Conexion();
            SqlConnection cn = null;

            try
            {
                cn = cnx.MtdAbrirConexion();

                var sql = @"
                    INSERT INTO PagosEmpleados
                        (IdEmpleado, Anio, Mes, SalarioBase,
                         HorasExtras, Bonos, Descuentos, PagoTotal,
                         FechaPago, MetodoPago, Estado,
                         UsuarioAuditoria, FechaAuditoria)
                    VALUES
                        (@IdEmpleado, @Anio, @Mes, @SueldoBase,
                         @HorasExtras, @Bonificacion, @Descuento, @TotalPago,
                         @FechaPago, @MetodoPago, @Estado,
                         @UsuarioAuditoria, @FechaAuditoria);";

                using (var cmd = new SqlCommand(sql, cn))
                {
                    cmd.Parameters.AddWithValue("@IdEmpleado", p.IdEmpleado);
                    cmd.Parameters.AddWithValue("@Anio", p.Anio);
                    cmd.Parameters.AddWithValue("@Mes", p.Mes);
                    cmd.Parameters.AddWithValue("@SueldoBase", p.SueldoBase);
                    cmd.Parameters.AddWithValue("@HorasExtras", p.HorasExtras);
                    cmd.Parameters.AddWithValue("@Bonificacion", p.Bonificacion);
                    cmd.Parameters.AddWithValue("@Descuento", p.Descuento);
                    cmd.Parameters.AddWithValue("@TotalPago", p.TotalPago);
                    cmd.Parameters.AddWithValue("@FechaPago", SafeSqlDate(p.FechaPago).Date);
                    cmd.Parameters.AddWithValue("@MetodoPago", (object)p.MetodoPago ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Estado", p.Estado);
                    cmd.Parameters.AddWithValue("@UsuarioAuditoria", (object)p.UsuarioAuditoria ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@FechaAuditoria", SafeSqlDate(p.FechaAuditoria));

                    cmd.ExecuteNonQuery();
                }
            }
            finally
            {
                cnx.MtdCerrarConexion();
            }
        }

        public void Actualizar(PagoEmpleado p)
        {
            var cnx = new Conexion();
            SqlConnection cn = null;

            try
            {
                cn = cnx.MtdAbrirConexion();

                var sql = @"
                    UPDATE PagosEmpleados SET
                        IdEmpleado   = @IdEmpleado,
                        Anio         = @Anio,
                        Mes          = @Mes,
                        SalarioBase  = @SueldoBase,
                        HorasExtras  = @HorasExtras,
                        Bonos        = @Bonificacion,
                        Descuentos   = @Descuento,
                        PagoTotal    = @TotalPago,
                        FechaPago    = @FechaPago,
                        MetodoPago   = @MetodoPago,
                        Estado       = @Estado,
                        UsuarioAuditoria = @UsuarioAuditoria,
                        FechaAuditoria   = @FechaAuditoria
                    WHERE IdPago = @IdPagoEmpleado;";

                using (var cmd = new SqlCommand(sql, cn))
                {
                    cmd.Parameters.AddWithValue("@IdPagoEmpleado", p.IdPagoEmpleado);
                    cmd.Parameters.AddWithValue("@IdEmpleado", p.IdEmpleado);
                    cmd.Parameters.AddWithValue("@Anio", p.Anio);
                    cmd.Parameters.AddWithValue("@Mes", p.Mes);
                    cmd.Parameters.AddWithValue("@SueldoBase", p.SueldoBase);
                    cmd.Parameters.AddWithValue("@HorasExtras", p.HorasExtras);
                    cmd.Parameters.AddWithValue("@Bonificacion", p.Bonificacion);
                    cmd.Parameters.AddWithValue("@Descuento", p.Descuento);
                    cmd.Parameters.AddWithValue("@TotalPago", p.TotalPago);
                    cmd.Parameters.AddWithValue("@FechaPago", SafeSqlDate(p.FechaPago).Date);
                    cmd.Parameters.AddWithValue("@MetodoPago", (object)p.MetodoPago ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Estado", p.Estado);
                    cmd.Parameters.AddWithValue("@UsuarioAuditoria", (object)p.UsuarioAuditoria ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@FechaAuditoria", SafeSqlDate(p.FechaAuditoria));

                    cmd.ExecuteNonQuery();
                }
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
                var sql = "DELETE FROM PagosEmpleados WHERE IdPago = @Id;";
                using (var cmd = new SqlCommand(sql, cn))
                {
                    cmd.Parameters.AddWithValue("@Id", id);
                    cmd.ExecuteNonQuery();
                }
            }
            finally
            {
                cnx.MtdCerrarConexion();
            }
        }
    }
}