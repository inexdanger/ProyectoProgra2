using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using Krypton.Toolkit;

namespace ProyectoPrograII
{
    public partial class FrmReportePagos : KryptonForm
    {
        private readonly ErrorProvider _ep = new ErrorProvider();

        public FrmReportePagos()
        {
            InitializeComponent();

            _ep.BlinkStyle = ErrorBlinkStyle.NeverBlink;

            dtDesde.Value = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            dtHasta.Value = DateTime.Now.Date;

            if (cboTipo.DropDownStyle != ComboBoxStyle.DropDownList)
                cboTipo.DropDownStyle = ComboBoxStyle.DropDownList;

            if (cboTipo.Items.Count == 0)
            {
                cboTipo.Items.AddRange(new object[] { "Clientes", "Empleados", "Distribuidores" });
            }
            if (cboTipo.SelectedIndex < 0) cboTipo.SelectedIndex = 0;
        }

        private bool ValidateFilters()
        {
            _ep.Clear();
            var ok = true;

            if (dtDesde.Value.Date > dtHasta.Value.Date)
            {
                _ep.SetError(dtDesde, "La fecha 'Desde' no puede ser mayor que 'Hasta'.");
                _ep.SetError(dtHasta, "Revisa el rango de fechas.");
                ok = false;
            }

            if (cboTipo.SelectedIndex < 0)
            {
                _ep.SetError(cboTipo, "Selecciona un tipo de pago.");
                ok = false;
            }

            return ok;
        }

        private void btnVerReporte_Click(object sender, EventArgs e)
        {
            if (!ValidateFilters()) return;

            try
            {
                using (var cn = new Datos.Conexion().MtdAbrirConexion())
                using (var cmd = new SqlCommand())
                {
                    cmd.Connection = cn;
                    cmd.Parameters.Add("@Desde", SqlDbType.Date).Value = dtDesde.Value.Date;
                    cmd.Parameters.Add("@Hasta", SqlDbType.Date).Value = dtHasta.Value.Date;

                    var tipo = (cboTipo.Text ?? "").Trim().ToUpperInvariant();

                    if (tipo == "CLIENTES")
                    {
                        cmd.CommandText = @"
SELECT  pc.IdPagoCliente      AS IdPago,
        pc.IdVenta,
        v.IdCliente,
        c.Nombres              AS Cliente,
        pc.Fecha,
        pc.Monto,
        pc.MetodoPago,
        pc.ReferenciaPago,
        pc.Estado,
        pc.UsuarioAuditoria,
        pc.FechaAuditoria
FROM    PagoClientes pc
JOIN    Ventas v       ON v.IdVenta   = pc.IdVenta
JOIN    Clientes c     ON c.IdCliente = v.IdCliente
WHERE   pc.Fecha >= @Desde
AND     pc.Fecha <  DATEADD(day, 1, @Hasta)
ORDER BY pc.Fecha DESC, pc.IdPagoCliente DESC;";
                    }
                    else if (tipo == "EMPLEADOS")
                    {
                        cmd.CommandText = @"
SELECT  pe.IdPagoEmpleado     AS IdPago,
        pe.IdEmpleado,
        e.Nombres             AS Empleado,
        pe.Anio,
        pe.Mes,
        pe.SalarioBase,
        pe.HorasExtras,
        pe.Bonos,
        pe.Descuentos,
        pe.PagoTotal,
        pe.MetodoPago,
        pe.ReferenciaPago,
        pe.Estado,
        pe.Fecha,
        pe.UsuarioAuditoria,
        pe.FechaAuditoria
FROM    PagoEmpleados pe
JOIN    Empleados e    ON e.IdEmpleado = pe.IdEmpleado
WHERE   pe.Fecha >= @Desde
AND     pe.Fecha <  DATEADD(day, 1, @Hasta)
ORDER BY pe.Fecha DESC, pe.IdPagoEmpleado DESC;";
                    }
                    else
                    {
                        cmd.CommandText = @"
SELECT  pd.IdPagoDistribuidor AS IdPago,
        pd.IdDistribuidor,
        d.NombreDistribuidor   AS Distribuidor,
        pd.Fecha,
        pd.Monto,
        pd.MetodoPago,
        pd.ReferenciaPago,
        pd.Estado,
        pd.UsuarioAuditoria,
        pd.FechaAuditoria
FROM    PagoDistribuidores pd
JOIN    Distribuidores d ON d.IdDistribuidor = pd.IdDistribuidor
WHERE   pd.Fecha >= @Desde
AND     pd.Fecha <  DATEADD(day, 1, @Hasta)
ORDER BY pd.Fecha DESC, pd.IdPagoDistribuidor DESC;";
                    }

                    var da = new SqlDataAdapter(cmd);
                    var dt = new DataTable();
                    da.Fill(dt);

                    RenderTable(dt);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo generar el reporte de pagos.\n" + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RenderTable(DataTable dt)
        {
            reportHost.Controls.Clear();

            var header = new Label
            {
                Dock = DockStyle.Top,
                Height = 48,
                TextAlign = System.Drawing.ContentAlignment.MiddleLeft,
                Padding = new Padding(10, 10, 10, 0),
                Text = $"Tipo: {cboTipo.Text} | " +
                       $"Rango: {dtDesde.Value:yyyy-MM-dd} a {dtHasta.Value:yyyy-MM-dd} | " +
                       $"Registros: {dt.Rows.Count}"
            };

            var grid = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AutoGenerateColumns = true,
                DataSource = dt,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false
            };

            if (dt.Columns.Contains("FechaAuditoria"))
            {
                grid.DefaultCellStyle.Format = "yyyy-MM-dd HH:mm";
            }

            reportHost.Controls.Add(grid);
            reportHost.Controls.Add(header);
        }
    }
}
