using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using Krypton.Toolkit;

namespace ProyectoPrograII
{
    public partial class FrmReporteInventario : KryptonForm
    {
        private readonly ErrorProvider _ep = new ErrorProvider();

        public FrmReporteInventario()
        {
            InitializeComponent();

            _ep.BlinkStyle = ErrorBlinkStyle.NeverBlink;

            cboSucursal.DropDownStyle = ComboBoxStyle.DropDownList;

            LoadSucursales();
        }

        private void LoadSucursales()
        {
            try
            {
                using (var cn = new Datos.Conexion().MtdAbrirConexion())
                using (var cmd = new SqlCommand(
                    "SELECT IdSucursal, NombreSucursal FROM Sucursales ORDER BY NombreSucursal", cn))
                using (var dr = cmd.ExecuteReader())
                {
                    var dt = new DataTable();
                    dt.Load(dr);

                    var row = dt.NewRow();
                    row["IdSucursal"] = DBNull.Value;
                    row["NombreSucursal"] = "-- Todas --";
                    dt.Rows.InsertAt(row, 0);

                    cboSucursal.DataSource = dt;
                    cboSucursal.DisplayMember = "NombreSucursal";
                    cboSucursal.ValueMember = "IdSucursal";
                    cboSucursal.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                cboSucursal.DataSource = null;
                MessageBox.Show("No se pudo cargar la lista de sucursales.\n" + ex.Message,
                    "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private int? GetSucursalIdSeleccionada()
        {
            if (cboSucursal?.SelectedIndex <= 0) return null;
            if (cboSucursal?.SelectedValue == null) return null;
            return int.TryParse(cboSucursal.SelectedValue.ToString(), out var id) ? id : (int?)null;
        }

        private bool ValidateFilters()
        {
            _ep.Clear();
            if (cboSucursal.SelectedIndex < 0)
            {
                _ep.SetError(cboSucursal, "Selecciona una sucursal o deja '-- Todas --'.");
                return false;
            }
            return true;
        }

        private void btnVerReporte_Click(object sender, EventArgs e)
        {
            if (!ValidateFilters()) return;

            var idSucursal = GetSucursalIdSeleccionada();

            try
            {
                using (var cn = new Datos.Conexion().MtdAbrirConexion())
                using (var cmd = new SqlCommand(@"
SELECT  i.IdInventario,
        i.IdSucursal,
        s.NombreSucursal        AS Sucursal,
        i.IdMaterial,
        m.Nombre                AS Material,
        m.CodigoBarra,
        m.Categoria,
        i.Cantidad,
        i.StockMinimo,
        i.FechaUltimaActualizacion,
        i.EstadoInventario,
        i.UsuarioAuditoria,
        i.FechaAuditoria
FROM    Inventarios i
JOIN    Sucursales s ON s.IdSucursal = i.IdSucursal
JOIN    Materiales m ON m.IdMaterial = i.IdMaterial
WHERE   (@IdSucursal IS NULL OR i.IdSucursal = @IdSucursal)
ORDER BY s.NombreSucursal, m.Nombre;", cn))
                {
                    cmd.Parameters.Add("@IdSucursal", SqlDbType.Int).Value =
                        (object)idSucursal ?? DBNull.Value;

                    var da = new SqlDataAdapter(cmd);
                    var dt = new DataTable();
                    da.Fill(dt);

                    RenderTable(dt, idSucursal);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo generar el reporte de inventario.\n" + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RenderTable(DataTable dt, int? idSucursal)
        {
            reportHost.Controls.Clear();

            var header = new Label
            {
                Dock = DockStyle.Top,
                Height = 48,
                TextAlign = System.Drawing.ContentAlignment.MiddleLeft,
                Padding = new Padding(10, 10, 10, 0),
                Text = $"Sucursal: {(idSucursal.HasValue ? cboSucursal.Text : "Todas")} | " +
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

            if (dt.Columns.Contains("FechaUltimaActualizacion"))
                grid.Columns["FechaUltimaActualizacion"].DefaultCellStyle.Format = "yyyy-MM-dd";
            if (dt.Columns.Contains("FechaAuditoria"))
                grid.Columns["FechaAuditoria"].DefaultCellStyle.Format = "yyyy-MM-dd HH:mm";

            reportHost.Controls.Add(grid);
            reportHost.Controls.Add(header);
        }

        private void btnRefrescar_Click(object sender, EventArgs e)
        {
            LoadSucursales();
            reportHost.Controls.Clear();
            _ep.Clear();
        }
    }
}
