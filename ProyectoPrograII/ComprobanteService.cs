using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Diagnostics;
using System.IO;
using iTextSharp.text;
using iTextSharp.text.pdf;
using Datos; 

namespace ProyectoPrograII.Servicios
{
    public class ComprobanteService
    {
        private readonly Conexion _conexion = new Conexion();

        public string GenerarComprobanteVenta(int idVenta, string rutaSalida)
        {
            string qVenta = @"
                SELECT v.IdVenta, v.FechaVenta, v.TotalVenta, v.MetodoPago,
                       s.NombreSucursal,
                       c.Nombres AS ClienteNombre, c.Nit AS ClienteNit,
                       c.Telefono AS ClienteTelefono,
                       v.UsuarioAuditoria, v.FechaAuditoria
                FROM Ventas v
                INNER JOIN Clientes c ON v.IdCliente = c.IdCliente
                INNER JOIN Sucursales s ON v.IdSucursal = s.IdSucursal
                WHERE v.IdVenta = @id;
            ";

            string qDetalle = @"
                SELECT dv.Cantidad,
                       m.Nombre AS Material,
                       dv.PrecioUnitario,
                       dv.Descuento,
                       dv.Impuesto,
                       dv.Total
                FROM DetalleVentas dv
                INNER JOIN Materiales m ON dv.IdMaterial = m.IdMaterial
                WHERE dv.IdVenta = @id;
            ";

            string nombreSucursal = "";
            string fechaVenta = "";
            string metodoPago = "";
            string clienteNom = "";
            string clienteNit = "";
            string clienteTel = "";
            string usuarioAud = "";
            string fechaAud = "";
            decimal totalVenta = 0m;

            var detalleRows = new List<(int Cantidad, string Material, decimal PrecioUnitario, decimal Descuento, decimal Impuesto, decimal TotalLinea)>();

            var cn = _conexion.MtdAbrirConexion();
            try
            {
                using (var cmd = new SqlCommand(qVenta, cn))
                {
                    cmd.Parameters.AddWithValue("@id", idVenta);
                    using (var dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            nombreSucursal = dr["NombreSucursal"].ToString();
                            fechaVenta = ((DateTime)dr["FechaVenta"]).ToString("yyyy-MM-dd");
                            metodoPago = dr["MetodoPago"].ToString();
                            clienteNom = dr["ClienteNombre"].ToString();
                            clienteNit = dr["ClienteNit"]?.ToString();
                            clienteTel = dr["ClienteTelefono"]?.ToString();
                            usuarioAud = dr["UsuarioAuditoria"]?.ToString();
                            fechaAud = ((DateTime)dr["FechaAuditoria"]).ToString("yyyy-MM-dd HH:mm");
                            totalVenta = (decimal)dr["TotalVenta"];
                        }
                    }
                }

                using (var cmd = new SqlCommand(qDetalle, cn))
                {
                    cmd.Parameters.AddWithValue("@id", idVenta);
                    using (var dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            detalleRows.Add((
                                Cantidad: Convert.ToInt32(dr["Cantidad"]),
                                Material: dr["Material"].ToString(),
                                PrecioUnitario: (decimal)dr["PrecioUnitario"],
                                Descuento: (decimal)dr["Descuento"],
                                Impuesto: (decimal)dr["Impuesto"],
                                TotalLinea: (decimal)dr["Total"]
                            ));
                        }
                    }
                }
            }
            finally
            {
                _conexion.MtdCerrarConexion();
            }

            string pdfPath = Path.Combine(rutaSalida, $"ComprobanteVenta_{idVenta}.pdf");

            using (var fs = new FileStream(pdfPath, FileMode.Create, FileAccess.Write))
            {
                var doc = new Document(PageSize.A4, 36, 36, 36, 36);
                var writer = PdfWriter.GetInstance(doc, fs);
                doc.Open();

                var fontTitle = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 14);
                var fontSub = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 10);
                var fontNorm = FontFactory.GetFont(FontFactory.HELVETICA, 10);

                doc.Add(new Paragraph("Ferretería Ferre502 S.A.", fontTitle));
                doc.Add(new Paragraph("Comprobante de Venta", fontSub));
                doc.Add(new Paragraph($"No. Venta: {idVenta}", fontNorm));
                doc.Add(new Paragraph($"Fecha: {fechaVenta}", fontNorm));
                doc.Add(new Paragraph($"Sucursal: {nombreSucursal}", fontNorm));
                doc.Add(new Paragraph(" "));

                doc.Add(new Paragraph("Cliente", fontSub));
                doc.Add(new Paragraph($"Nombre: {clienteNom}", fontNorm));
                doc.Add(new Paragraph($"NIT: {clienteNit}", fontNorm));
                doc.Add(new Paragraph($"Teléfono: {clienteTel}", fontNorm));
                doc.Add(new Paragraph($"Método de pago: {metodoPago}", fontNorm));
                doc.Add(new Paragraph(" "));

                var table = new PdfPTable(6);
                table.WidthPercentage = 100;
                table.SetWidths(new float[] { 10, 30, 15, 15, 15, 15 });

                void H(string t) => table.AddCell(new PdfPCell(new Phrase(t, fontSub)));
                void C(string t) => table.AddCell(new PdfPCell(new Phrase(t, fontNorm)));

                H("Cant.");
                H("Descripción");
                H("P.Unit");
                H("Desc.");
                H("Imp.");
                H("Total");

                foreach (var row in detalleRows)
                {
                    C(row.Cantidad.ToString());
                    C(row.Material);
                    C(row.PrecioUnitario.ToString("0.00"));
                    C(row.Descuento.ToString("0.00"));
                    C(row.Impuesto.ToString("0.00"));
                    C(row.TotalLinea.ToString("0.00"));
                }

                doc.Add(table);
                doc.Add(new Paragraph(" "));

                doc.Add(new Paragraph($"Total Venta: Q {totalVenta:0.00}", fontSub));
                doc.Add(new Paragraph(" "));
                doc.Add(new Paragraph("Documento generado electrónicamente.", fontNorm));
                doc.Add(new Paragraph($"Usuario registro: {usuarioAud}", fontNorm));
                doc.Add(new Paragraph($"Fecha registro: {fechaAud}", fontNorm));
                doc.Add(new Paragraph(" "));


                doc.Add(new Paragraph("____________________________________", fontNorm));
                doc.Add(new Paragraph("Firma / Recibí conforme", fontNorm));

                doc.Close();
                writer.Close();
            }

            AbrirPdf(pdfPath);
            return pdfPath;
        }

        public string GenerarComprobanteEnvio(int idEnvio, string rutaSalida)
        {
            string qEnvio = @"
                SELECT e.IdEnvio, e.FechaEnvio, e.DireccionEnvio, e.VehiculoAsignado,
                       e.CostoEnvio, e.UsuarioAuditoria, e.FechaAuditoria,
                       v.IdVenta, s.NombreSucursal,
                       c.Nombres AS ClienteNombre
                FROM Envios e
                INNER JOIN Ventas v ON e.IdVenta = v.IdVenta
                INNER JOIN Sucursales s ON v.IdSucursal = s.IdSucursal
                INNER JOIN Clientes c ON v.IdCliente = c.IdCliente
                WHERE e.IdEnvio = @id;
            ";

            string qDetalleEnvio = @"
                SELECT de.Cantidad,
                       m.Nombre AS Material,
                       de.CostoUnitario,
                       de.CostoTotal
                FROM DetalleEnvios de
                INNER JOIN Materiales m ON de.IdMaterial = m.IdMaterial
                WHERE de.IdEnvio = @id;
            ";

            string nombreSucursal = "";
            string fechaEnvio = "";
            string clienteNom = "";
            string direccionEnvio = "";
            string vehiculo = "";
            decimal costoEnvio = 0m;
            string usuarioAud = "";
            string fechaAud = "";

            var detalleRows = new List<(int Cantidad, string Material, decimal CostoUnitario, decimal CostoTotal)>();

            var cn = _conexion.MtdAbrirConexion();
            try
            {
                using (var cmd = new SqlCommand(qEnvio, cn))
                {
                    cmd.Parameters.AddWithValue("@id", idEnvio);
                    using (var dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            nombreSucursal = dr["NombreSucursal"].ToString();
                            fechaEnvio = ((DateTime)dr["FechaEnvio"]).ToString("yyyy-MM-dd");
                            clienteNom = dr["ClienteNombre"].ToString();
                            direccionEnvio = dr["DireccionEnvio"].ToString();
                            vehiculo = dr["VehiculoAsignado"].ToString();
                            costoEnvio = dr["CostoEnvio"] == DBNull.Value ? 0m : (decimal)dr["CostoEnvio"];
                            usuarioAud = dr["UsuarioAuditoria"]?.ToString();
                            fechaAud = ((DateTime)dr["FechaAuditoria"]).ToString("yyyy-MM-dd HH:mm");
                        }
                    }
                }

                using (var cmd = new SqlCommand(qDetalleEnvio, cn))
                {
                    cmd.Parameters.AddWithValue("@id", idEnvio);
                    using (var dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            detalleRows.Add((
                                Cantidad: Convert.ToInt32(dr["Cantidad"]),
                                Material: dr["Material"].ToString(),
                                CostoUnitario: (decimal)dr["CostoUnitario"],
                                CostoTotal: (decimal)dr["CostoTotal"]
                            ));
                        }
                    }
                }
            }
            finally
            {
                _conexion.MtdCerrarConexion();
            }

            string pdfPath = Path.Combine(rutaSalida, $"ComprobanteEnvio_{idEnvio}.pdf");

            using (var fs = new FileStream(pdfPath, FileMode.Create, FileAccess.Write))
            {
                var doc = new Document(PageSize.A4, 36, 36, 36, 36);
                var writer = PdfWriter.GetInstance(doc, fs);
                doc.Open();

                var fontTitle = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 14);
                var fontSub = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 10);
                var fontNorm = FontFactory.GetFont(FontFactory.HELVETICA, 10);

                doc.Add(new Paragraph("Ferretería Ferre502 S.A.", fontTitle));
                doc.Add(new Paragraph("Guía de Envío", fontSub));
                doc.Add(new Paragraph($"No. Envío: {idEnvio}", fontNorm));
                doc.Add(new Paragraph($"Fecha de Envío: {fechaEnvio}", fontNorm));
                doc.Add(new Paragraph($"Sucursal Origen: {nombreSucursal}", fontNorm));
                doc.Add(new Paragraph(" "));

                doc.Add(new Paragraph("Entrega", fontSub));
                doc.Add(new Paragraph($"Cliente: {clienteNom}", fontNorm));
                doc.Add(new Paragraph($"Dirección de Envío: {direccionEnvio}", fontNorm));
                doc.Add(new Paragraph($"Vehículo Asignado: {vehiculo}", fontNorm));
                doc.Add(new Paragraph($"Costo de Envío: Q {costoEnvio:0.00}", fontNorm));
                doc.Add(new Paragraph(" "));

                var table = new PdfPTable(4);
                table.WidthPercentage = 100;
                table.SetWidths(new float[] { 10, 50, 20, 20 });

                void H(string t) => table.AddCell(new PdfPCell(new Phrase(t, fontSub)));
                void C(string t) => table.AddCell(new PdfPCell(new Phrase(t, fontNorm)));

                H("Cant.");
                H("Material");
                H("Costo Unit.");
                H("Costo Total");

                foreach (var row in detalleRows)
                {
                    C(row.Cantidad.ToString());
                    C(row.Material);
                    C(row.CostoUnitario.ToString("0.00"));
                    C(row.CostoTotal.ToString("0.00"));
                }

                doc.Add(table);
                doc.Add(new Paragraph(" "));

                doc.Add(new Paragraph("Documento generado electrónicamente.", fontNorm));
                doc.Add(new Paragraph($"Usuario registro: {usuarioAud}", fontNorm));
                doc.Add(new Paragraph($"Fecha registro: {fechaAud}", fontNorm));
                doc.Add(new Paragraph(" "));

                doc.Add(new Paragraph("____________________________________", fontNorm));
                doc.Add(new Paragraph("Recibí conforme", fontNorm));

                doc.Close();
                writer.Close();
            }

            AbrirPdf(pdfPath);
            return pdfPath;
        }

        public string GenerarComprobantePagoEmpleado(int idPagoEmpleado, string rutaSalida)
        {
            string qPago = @"
        SELECT 
            p.IdPago               AS IdPagoEmpleado,
            p.IdEmpleado           AS IdEmpleado,
            p.Anio                 AS Anio,
            p.Mes                  AS Mes,
            p.SalarioBase          AS SueldoBase,
            p.HorasExtras          AS HorasExtras,
            p.Bonos                AS Bonificacion,
            p.Descuentos           AS Descuento,
            p.PagoTotal            AS TotalPago,
            p.FechaPago            AS FechaPago,
            p.MetodoPago           AS MetodoPago,
            p.Estado               AS Estado,
            p.UsuarioAuditoria     AS UsuarioAuditoria,
            p.FechaAuditoria       AS FechaAuditoria,
            e.Nombres              AS EmpleadoNombre,
            e.Cargo                AS Cargo
        FROM PagosEmpleados p
        INNER JOIN Empleados e ON p.IdEmpleado = e.IdEmpleado
        WHERE p.IdPago = @id;
    ";

            string empleadoNombre = "";
            string cargo = "";
            string fechaPago = "";
            int anio = 0;
            int mes = 0;
            decimal sueldoBase = 0m;
            int horasExtras = 0;
            decimal bonificacion = 0m;
            decimal descuento = 0m;
            decimal totalPago = 0m;
            string metodoPago = "";
            string usuarioAud = "";
            string fechaAud = "";

            var cn = _conexion.MtdAbrirConexion();
            try
            {
                using (var cmd = new SqlCommand(qPago, cn))
                {
                    cmd.Parameters.AddWithValue("@id", idPagoEmpleado);

                    using (var dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            empleadoNombre = dr["EmpleadoNombre"]?.ToString();
                            cargo = dr["Cargo"] == DBNull.Value ? "" : dr["Cargo"].ToString();

                            fechaPago = ((DateTime)dr["FechaPago"]).ToString("yyyy-MM-dd");

                            anio = Convert.ToInt32(dr["Anio"]);
                            mes = Convert.ToInt32(dr["Mes"]);

                            sueldoBase = dr["SueldoBase"] == DBNull.Value ? 0m : (decimal)dr["SueldoBase"];
                            horasExtras = dr["HorasExtras"] == DBNull.Value ? 0 : Convert.ToInt32(dr["HorasExtras"]);
                            bonificacion = dr["Bonificacion"] == DBNull.Value ? 0m : (decimal)dr["Bonificacion"];
                            descuento = dr["Descuento"] == DBNull.Value ? 0m : (decimal)dr["Descuento"];
                            totalPago = dr["TotalPago"] == DBNull.Value ? 0m : (decimal)dr["TotalPago"];

                            metodoPago = dr["MetodoPago"]?.ToString();
                            usuarioAud = dr["UsuarioAuditoria"]?.ToString();
                            fechaAud = ((DateTime)dr["FechaAuditoria"]).ToString("yyyy-MM-dd HH:mm");
                        }
                        else
                        {
                            throw new Exception("No se encontró el pago solicitado.");
                        }
                    }
                }
            }
            finally
            {
                _conexion.MtdCerrarConexion();
            }

            string pdfPath = Path.Combine(rutaSalida, $"ReciboPagoEmpleado_{idPagoEmpleado}.pdf");

            using (var fs = new FileStream(pdfPath, FileMode.Create, FileAccess.Write))
            {
                var doc = new iTextSharp.text.Document(PageSize.A4, 36, 36, 36, 36);
                var writer = PdfWriter.GetInstance(doc, fs);
                doc.Open();

                var fontTitle = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 14);
                var fontSub = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 10);
                var fontNorm = FontFactory.GetFont(FontFactory.HELVETICA, 10);

                doc.Add(new Paragraph("Ferretería Ferre502 S.A.", fontTitle));
                doc.Add(new Paragraph("Recibo de Pago de Empleado", fontSub));
                doc.Add(new Paragraph($"No. Pago: {idPagoEmpleado}", fontNorm));
                doc.Add(new Paragraph($"Fecha de Pago: {fechaPago}", fontNorm));
                doc.Add(new Paragraph(" "));

                doc.Add(new Paragraph("Empleado", fontSub));
                doc.Add(new Paragraph($"Nombre: {empleadoNombre}", fontNorm));
                if (!string.IsNullOrWhiteSpace(cargo))
                    doc.Add(new Paragraph($"Cargo: {cargo}", fontNorm));
                doc.Add(new Paragraph($"Periodo pagado: {mes:00}/{anio}", fontNorm));
                doc.Add(new Paragraph($"Método de Pago: {metodoPago}", fontNorm));
                doc.Add(new Paragraph(" "));

                var table = new PdfPTable(2);
                table.WidthPercentage = 70f;
                table.SetWidths(new float[] { 50f, 20f });

                void H(string t) => table.AddCell(new PdfPCell(new Phrase(t, fontSub)));
                void C(string t) => table.AddCell(new PdfPCell(new Phrase(t, fontNorm)));

                H("Sueldo Base");
                C("Q " + sueldoBase.ToString("0.00"));

                H("Horas Extras (cant.)");
                C(horasExtras.ToString());

                H("Bonificación");
                C("Q " + bonificacion.ToString("0.00"));

                H("Descuento");
                C("Q " + descuento.ToString("0.00"));

                H("Total a Pagar");
                C("Q " + totalPago.ToString("0.00"));

                doc.Add(table);
                doc.Add(new Paragraph(" "));

                doc.Add(new Paragraph("Documento generado electrónicamente.", fontNorm));
                doc.Add(new Paragraph($"Usuario registro: {usuarioAud}", fontNorm));
                doc.Add(new Paragraph($"Fecha registro: {fechaAud}", fontNorm));
                doc.Add(new Paragraph(" "));

                doc.Add(new Paragraph("____________________________________", fontNorm));
                doc.Add(new Paragraph("Firma del Empleado / Recibí conforme", fontNorm));

                doc.Close();
                writer.Close();
            }

            AbrirPdf(pdfPath);
            return pdfPath;
        }


        private void AbrirPdf(string ruta)
        {
            try
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = ruta,
                    UseShellExecute = true
                });
            }
            catch { }
        }
    }
}
