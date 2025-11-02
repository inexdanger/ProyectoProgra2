using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using Krypton.Toolkit;

namespace ProyectoPrograII
{
    public partial class FrmReporteVentas : KryptonForm
    {
        private readonly ErrorProvider _ep = new ErrorProvider();

        public FrmReporteVentas()
        {
            InitializeComponent();

            _ep.BlinkStyle = ErrorBlinkStyle.NeverBlink;

            dtDesde.Value = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            dtHasta.Value = DateTime.Now.Date;

            cboCliente.DropDownStyle = ComboBoxStyle.DropDownList;
            dtDesde.Format = DateTimePickerFormat.Short;
            dtHasta.Format = DateTimePickerFormat.Short;

            LoadClientesCombo();
        }

        private void LoadClientesCombo()
        {
            try
            {
                using (var cn = new Datos.Conexion().MtdAbrirConexion())
                using (var cmd = new SqlCommand(
                    "SELECT IdCliente, Nombres FROM Clientes ORDER BY Nombres", cn))
                using (var dr = cmd.ExecuteReader())
                {
                    var dt = new DataTable();
                    dt.Load(dr);

                    var row = dt.NewRow();
                    row["IdCliente"] = DBNull.Value;
                    row["Nombres"] = "-- Todos --";
                    dt.Rows.InsertAt(row, 0);

                    cboCliente.DataSource = dt;
                    cboCliente.DisplayMember = "Nombres";
                    cboCliente.ValueMember = "IdCliente";
                    cboCliente.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                cboCliente.DataSource = null;
                MessageBox.Show("No se pudo cargar la lista de clientes.\n" + ex.Message,
                    "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private int? GetClienteIdSeleccionado()
        {
            if (cboCliente?.SelectedIndex <= 0) return null;
            if (cboCliente?.SelectedValue == null) return null;
            return int.TryParse(cboCliente.SelectedValue.ToString(), out var id) ? id : (int?)null;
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
            return ok;
        }

        private void btnVerReporte_Click(object sender, EventArgs e)
        {
            if (!ValidateFilters()) return;

            var idCliente = GetClienteIdSeleccionado();

            try
            {
                using (var cn = new Datos.Conexion().MtdAbrirConexion())
                using (var cmd = new SqlCommand(@"
                    SELECT  v.IdVenta,
                            v.IdCliente,
                            c.Nombres       AS Cliente,
                            v.IdSucursal,
                            s.NombreSucursal AS Sucursal,
                            v.FechaVenta,
                            v.TotalVenta,
                            v.MetodoPago,
                            v.Estado
                    FROM    Ventas v
                    JOIN    Clientes   c ON c.IdCliente  = v.IdCliente
                    JOIN    Sucursales s ON s.IdSucursal = v.IdSucursal
                    WHERE   v.FechaVenta >= @Desde
                    AND     v.FechaVenta <  DATEADD(day, 1, @Hasta)
                    AND     (@IdCliente IS NULL OR v.IdCliente = @IdCliente)
                    ORDER BY v.FechaVenta DESC, v.IdVenta DESC;", cn))
                {
                    cmd.Parameters.Add("@Desde", SqlDbType.Date).Value = dtDesde.Value.Date;
                    cmd.Parameters.Add("@Hasta", SqlDbType.Date).Value = dtHasta.Value.Date;
                    cmd.Parameters.Add("@IdCliente", SqlDbType.Int).Value = (object)idCliente ?? DBNull.Value;

                    var da = new SqlDataAdapter(cmd);
                    var dt = new DataTable();
                    da.Fill(dt);

                    RenderTable(dt, idCliente);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo generar el reporte de ventas.\n" + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RenderTable(DataTable dt, int? idCliente)
        {
            reportHost.Controls.Clear();

            var header = new Label
            {
                Dock = DockStyle.Top,
                Height = 48,
                TextAlign = System.Drawing.ContentAlignment.MiddleLeft,
                Padding = new Padding(10, 10, 10, 0),
                Text = $"Rango: {dtDesde.Value:yyyy-MM-dd} a {dtHasta.Value:yyyy-MM-dd} | " +
                       $"Cliente: {(idCliente.HasValue ? cboCliente.Text : "Todos")} | " +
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

            reportHost.Controls.Add(grid);
            reportHost.Controls.Add(header);
        }
    }
}
