using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using Entidades;

namespace Datos
{
    public class DashVentasDatos
    {
        private readonly Conexion conexion = new Conexion();

        public DashVentasKpi ObtenerKpis(DateTime fechaInicio, DateTime fechaFin, int? idSucursal)
        {
            var result = new DashVentasKpi();

            var cn = conexion.MtdAbrirConexion();

            try
            {
                var cmd = new SqlCommand(@"
                    SELECT 
                        SUM(v.TotalVenta) AS TotalVendido,
                        COUNT(*)          AS CantidadVentas
                    FROM Ventas v
                    WHERE v.FechaVenta BETWEEN @fini AND @ffin
                      AND (@sucursal IS NULL OR v.IdSucursal = @sucursal);
                ", cn);

                cmd.Parameters.AddWithValue("@fini", fechaInicio.Date);
                cmd.Parameters.AddWithValue("@ffin", fechaFin.Date);
                if (idSucursal.HasValue)
                    cmd.Parameters.AddWithValue("@sucursal", idSucursal.Value);
                else
                    cmd.Parameters.AddWithValue("@sucursal", DBNull.Value);

                using (var dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        result.TotalVendido = dr["TotalVendido"] == DBNull.Value ? 0m : Convert.ToDecimal(dr["TotalVendido"]);
                        result.CantidadVentas = dr["CantidadVentas"] == DBNull.Value ? 0 : Convert.ToInt32(dr["CantidadVentas"]);
                    }
                }

                if (result.CantidadVentas > 0)
                    result.TicketPromedio = result.TotalVendido / result.CantidadVentas;
                else
                    result.TicketPromedio = 0m;
            }
            finally
            {
                conexion.MtdCerrarConexion();
            }

            return result;
        }

        public List<DashVentasBySucursal> ObtenerVentasPorSucursal(DateTime fechaInicio, DateTime fechaFin, int? idSucursal)
        {
            var lista = new List<DashVentasBySucursal>();
            var cn = conexion.MtdAbrirConexion();

            try
            {
                var cmd = new SqlCommand(@"
                    SELECT 
                        s.NombreSucursal,
                        SUM(v.TotalVenta) AS TotalVendido
                    FROM Ventas v
                    INNER JOIN Sucursales s ON v.IdSucursal = s.IdSucursal
                    WHERE v.FechaVenta BETWEEN @fini AND @ffin
                      AND (@sucursal IS NULL OR v.IdSucursal = @sucursal)
                    GROUP BY s.NombreSucursal
                    ORDER BY TotalVendido DESC;
                ", cn);

                cmd.Parameters.AddWithValue("@fini", fechaInicio.Date);
                cmd.Parameters.AddWithValue("@ffin", fechaFin.Date);
                if (idSucursal.HasValue)
                    cmd.Parameters.AddWithValue("@sucursal", idSucursal.Value);
                else
                    cmd.Parameters.AddWithValue("@sucursal", DBNull.Value);

                using (var dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        lista.Add(new DashVentasBySucursal
                        {
                            NombreSucursal = dr["NombreSucursal"].ToString(),
                            TotalVendido = dr["TotalVendido"] == DBNull.Value ? 0m : Convert.ToDecimal(dr["TotalVendido"])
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

        public List<DashTopMaterial> ObtenerTopMateriales(DateTime fechaInicio, DateTime fechaFin, int? idSucursal)
        {
            var lista = new List<DashTopMaterial>();
            var cn = conexion.MtdAbrirConexion();

            try
            {
                var cmd = new SqlCommand(@"
                    SELECT TOP 5
                        m.Nombre AS Material,
                        SUM(dv.Cantidad * dv.PrecioUnitario) AS MontoGenerado
                    FROM DetalleVentas dv
                    INNER JOIN Materiales m ON dv.IdMaterial = m.IdMaterial
                    INNER JOIN Ventas v ON dv.IdVenta = v.IdVenta
                    WHERE v.FechaVenta BETWEEN @fini AND @ffin
                      AND (@sucursal IS NULL OR v.IdSucursal = @sucursal)
                    GROUP BY m.Nombre
                    ORDER BY MontoGenerado DESC;
                ", cn);

                cmd.Parameters.AddWithValue("@fini", fechaInicio.Date);
                cmd.Parameters.AddWithValue("@ffin", fechaFin.Date);
                if (idSucursal.HasValue)
                    cmd.Parameters.AddWithValue("@sucursal", idSucursal.Value);
                else
                    cmd.Parameters.AddWithValue("@sucursal", DBNull.Value);

                using (var dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        lista.Add(new DashTopMaterial
                        {
                            Material = dr["Material"].ToString(),
                            MontoGenerado = dr["MontoGenerado"] == DBNull.Value ? 0m : Convert.ToDecimal(dr["MontoGenerado"])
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

        public List<SucursalLite> ListarSucursales()
        {
            var lista = new List<SucursalLite>();
            var cn = conexion.MtdAbrirConexion();

            try
            {
                var cmd = new SqlCommand(@"
                    SELECT IdSucursal, NombreSucursal
                    FROM Sucursales
                    WHERE Estado = 1
                    ORDER BY NombreSucursal;
                ", cn);

                using (var dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        lista.Add(new SucursalLite
                        {
                            IdSucursal = Convert.ToInt32(dr["IdSucursal"]),
                            NombreSucursal = dr["NombreSucursal"].ToString()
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
    }
}
