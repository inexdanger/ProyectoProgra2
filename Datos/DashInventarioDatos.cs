using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using Entidades;

namespace Datos
{
    public class DashInventarioDatos
    {
        private readonly Conexion conexion = new Conexion();

        public List<SucursalLite> ListarSucursalesActivas()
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

        public List<EstadoInventarioOption> ListarEstadosInventario()
        {
            var lista = new List<EstadoInventarioOption>();

            lista.Add(new EstadoInventarioOption
            {
                Estado = null,
                Descripcion = "-- Todos --"
            });

            lista.Add(new EstadoInventarioOption
            {
                Estado = 1,
                Descripcion = "Activo"
            });

            lista.Add(new EstadoInventarioOption
            {
                Estado = 0,
                Descripcion = "Inactivo"
            });

            return lista;
        }

        public List<DashInvValorSucursal> ObtenerValorInventarioPorSucursal(int? idSucursal, int? estadoInv)
        {
            var lista = new List<DashInvValorSucursal>();
            var cn = conexion.MtdAbrirConexion();

            try
            {
                var cmd = new SqlCommand(@"
                    SELECT 
                        s.NombreSucursal,
                        SUM(i.Cantidad * m.Precio) AS ValorInventario
                    FROM Inventarios i
                    INNER JOIN Materiales m ON i.IdMaterial = m.IdMaterial
                    INNER JOIN Sucursales s ON i.IdSucursal = s.IdSucursal
                    WHERE (@idsuc IS NULL OR i.IdSucursal = @idsuc)
                      AND (@estadoInv IS NULL OR i.Estado = @estadoInv)
                    GROUP BY s.NombreSucursal
                    ORDER BY ValorInventario DESC;
                ", cn);

                if (idSucursal.HasValue)
                    cmd.Parameters.AddWithValue("@idsuc", idSucursal.Value);
                else
                    cmd.Parameters.AddWithValue("@idsuc", DBNull.Value);

                if (estadoInv.HasValue)
                    cmd.Parameters.AddWithValue("@estadoInv", estadoInv.Value);
                else
                    cmd.Parameters.AddWithValue("@estadoInv", DBNull.Value);

                using (var dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        lista.Add(new DashInvValorSucursal
                        {
                            NombreSucursal = dr["NombreSucursal"].ToString(),
                            ValorInventario = dr["ValorInventario"] == DBNull.Value ? 0m : Convert.ToDecimal(dr["ValorInventario"])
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

        public List<DashInvCritico> ObtenerCriticos(int? idSucursal, int? estadoInv, bool soloCritico)
        {
            var lista = new List<DashInvCritico>();
            var cn = conexion.MtdAbrirConexion();

            try
            {
                var cmd = new SqlCommand(@"
                    SELECT 
                        s.NombreSucursal,
                        m.Nombre AS Material,
                        i.Cantidad,
                        i.StockMinimo,
                        (i.StockMinimo - i.Cantidad) AS Falta
                    FROM Inventarios i
                    INNER JOIN Materiales m ON i.IdMaterial = m.IdMaterial
                    INNER JOIN Sucursales s ON i.IdSucursal = s.IdSucursal
                    WHERE (@idsuc IS NULL OR i.IdSucursal = @idsuc)
                      AND (@estadoInv IS NULL OR i.Estado = @estadoInv)
                      AND (
                            @soloCritico = 0
                            OR i.Cantidad < i.StockMinimo
                          )
                    ORDER BY Falta DESC;
                ", cn);

                if (idSucursal.HasValue)
                    cmd.Parameters.AddWithValue("@idsuc", idSucursal.Value);
                else
                    cmd.Parameters.AddWithValue("@idsuc", DBNull.Value);

                if (estadoInv.HasValue)
                    cmd.Parameters.AddWithValue("@estadoInv", estadoInv.Value);
                else
                    cmd.Parameters.AddWithValue("@estadoInv", DBNull.Value);

                cmd.Parameters.AddWithValue("@soloCritico", soloCritico ? 1 : 0);

                using (var dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        lista.Add(new DashInvCritico
                        {
                            NombreSucursal = dr["NombreSucursal"].ToString(),
                            Material = dr["Material"].ToString(),
                            Cantidad = dr["Cantidad"] == DBNull.Value ? 0m : Convert.ToDecimal(dr["Cantidad"]),
                            StockMinimo = dr["StockMinimo"] == DBNull.Value ? 0m : Convert.ToDecimal(dr["StockMinimo"]),
                            Falta = dr["Falta"] == DBNull.Value ? 0m : Convert.ToDecimal(dr["Falta"])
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

        public DashInvKpi CalcularKpis(int? idSucursal, int? estadoInv, bool soloCritico)
        {

            var kpi = new DashInvKpi();

            var valores = ObtenerValorInventarioPorSucursal(idSucursal, estadoInv);
            decimal total = 0m;
            foreach (var v in valores)
                total += v.ValorInventario;
            kpi.ValorInventarioTotal = total;

            var criticos = ObtenerCriticos(idSucursal, estadoInv, true);
            kpi.ItemsCriticos = criticos.Count;

            if (criticos.Count > 0)
                kpi.MaterialMasCritico = criticos[0].Material;
            else
                kpi.MaterialMasCritico = "Ninguno";

            return kpi;
        }
    }
}
