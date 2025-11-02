using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using Entidades;

namespace Datos
{
    public class DashEnviosDatos
    {
        private readonly Conexion conexion = new Conexion();

        public DashEnviosKpi ObtenerKpis(DateTime fechaInicio, DateTime fechaFin, int? estado)
        {
            var result = new DashEnviosKpi();
            var cn = conexion.MtdAbrirConexion();

            try
            {
                var cmd = new SqlCommand(@"
                    SELECT 
                        COUNT(*)          AS TotalEnvios,
                        SUM(e.CostoEnvio) AS CostoTotal
                    FROM Envios e
                    WHERE e.FechaEnvio BETWEEN @fini AND @ffin
                      AND (@estado IS NULL OR e.Estado = @estado);
                ", cn);

                cmd.Parameters.AddWithValue("@fini", fechaInicio.Date);
                cmd.Parameters.AddWithValue("@ffin", fechaFin.Date);
                if (estado.HasValue)
                    cmd.Parameters.AddWithValue("@estado", estado.Value);
                else
                    cmd.Parameters.AddWithValue("@estado", DBNull.Value);

                using (var dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        result.TotalEnvios = dr["TotalEnvios"] == DBNull.Value ? 0 : Convert.ToInt32(dr["TotalEnvios"]);
                        result.CostoTotal = dr["CostoTotal"] == DBNull.Value ? 0m : Convert.ToDecimal(dr["CostoTotal"]);
                    }
                }

                if (result.TotalEnvios > 0)
                    result.CostoPromedio = result.CostoTotal / result.TotalEnvios;
                else
                    result.CostoPromedio = 0m;
            }
            finally
            {
                conexion.MtdCerrarConexion();
            }

            return result;
        }

        public List<DashEnviosByVehiculo> ObtenerEnviosPorVehiculo(DateTime fechaInicio, DateTime fechaFin, int? estado)
        {
            var lista = new List<DashEnviosByVehiculo>();
            var cn = conexion.MtdAbrirConexion();

            try
            {
                var cmd = new SqlCommand(@"
                    SELECT 
                        e.VehiculoAsignado,
                        COUNT(*)          AS CantidadEnvios,
                        SUM(e.CostoEnvio) AS CostoTotal
                    FROM Envios e
                    WHERE e.FechaEnvio BETWEEN @fini AND @ffin
                      AND (@estado IS NULL OR e.Estado = @estado)
                    GROUP BY e.VehiculoAsignado
                    ORDER BY CantidadEnvios DESC;
                ", cn);

                cmd.Parameters.AddWithValue("@fini", fechaInicio.Date);
                cmd.Parameters.AddWithValue("@ffin", fechaFin.Date);
                if (estado.HasValue)
                    cmd.Parameters.AddWithValue("@estado", estado.Value);
                else
                    cmd.Parameters.AddWithValue("@estado", DBNull.Value);

                using (var dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        lista.Add(new DashEnviosByVehiculo
                        {
                            VehiculoAsignado = dr["VehiculoAsignado"].ToString(),
                            CantidadEnvios = dr["CantidadEnvios"] == DBNull.Value ? 0 : Convert.ToInt32(dr["CantidadEnvios"]),
                            CostoTotal = dr["CostoTotal"] == DBNull.Value ? 0m : Convert.ToDecimal(dr["CostoTotal"])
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

        public List<EstadoEnvioOption> ListarEstadosEnvio()
        {
            var lista = new List<EstadoEnvioOption>();

            lista.Add(new EstadoEnvioOption
            {
                Estado = null,
                Descripcion = "-- Todos --"
            });

            lista.Add(new EstadoEnvioOption
            {
                Estado = 1,
                Descripcion = "Entregado / Activo"
            });

            lista.Add(new EstadoEnvioOption
            {
                Estado = 0,
                Descripcion = "Pendiente / Inactivo"
            });

            return lista;
        }
    }
}
