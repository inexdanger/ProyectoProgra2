using System;
using System.Globalization;
using System.Windows.Forms;
using Krypton.Toolkit;
using Entidades;
using Datos;
using ProyectoPrograII.Servicios;
using System.IO;

namespace ProyectoPrograII
{
    public partial class FrmEnvios : KryptonForm
    {
        private enum EditMode { None, New, Edit }
        private EditMode _mode = EditMode.None;

        private readonly EnvioDatos _repo = new EnvioDatos();
        private readonly ErrorProvider _ep = new ErrorProvider();

        public FrmEnvios()
        {
            InitializeComponent();

            _ep.BlinkStyle = ErrorBlinkStyle.NeverBlink;

            WireEvents();
            LoadData();
            SetModeNone();
            ClearEditor();
        }

        private void WireEvents()
        {
            btnRefrescar.Click += (s, e) => { LoadData(); SetModeNone(); _ep.Clear(); };
            btnNuevo.Click += (s, e) => { ClearEditor(); SetModeNew(); };
            txtBuscar.TextChanged += (s, e) => LoadData();

            dgv.CellClick += (s, e) => LoadSelectedToEditor();
            dgv.CellDoubleClick += (s, e) => { LoadSelectedToEditor(); SetModeEdit(); };

            btnGuardar.Click += (s, e) => Save();
            btnCancelar.Click += (s, e) => { ClearEditor(); SetModeNone(); };
            btnEliminar.Click += (s, e) => Delete();

            txtCostoEnvio.KeyPress += ValidationHelpers.DecimalOnly_KeyPress;
            txtIdVenta.KeyPress += ValidationHelpers.DigitsOnly_KeyPress;
        }

        private void LoadData()
        {
            try
            {
                var filtro = txtBuscar?.Text?.Trim() ?? "";
                dgv.DataSource = _repo.Listar(filtro);
                dgv.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar envíos: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private Envio GetSelected() => dgv.CurrentRow?.DataBoundItem as Envio;

        private void LoadSelectedToEditor()
        {
            var e = GetSelected();
            if (e == null) return;

            txtIdEnvio.Text = e.IdEnvio.ToString();
            txtIdVenta.Text = e.IdVenta.ToString();
            dtpFechaEnvio.Value = e.FechaEnvio;
            txtDireccionEnvio.Text = e.DireccionEnvio;
            txtVehiculoAsignado.Text = e.VehiculoAsignado;
            txtCostoEnvio.Text = e.CostoEnvio.ToString("0.00");
            chkEstado.Checked = e.Estado;
            txtUsuarioAuditoria.Text = e.UsuarioAuditoria;
            dtpFechaAuditoria.Value = e.FechaAuditoria;

            SetModeEdit();
        }

        private void ClearEditor()
        {
            _ep.Clear();

            txtIdEnvio.Text = "0";
            txtIdVenta.Text = "";
            txtDireccionEnvio.Text = "";
            txtVehiculoAsignado.Text = "";
            txtCostoEnvio.Text = "0.00";
            chkEstado.Checked = true;

            dtpFechaEnvio.Value = DateTime.Now;
            txtUsuarioAuditoria.Text = Environment.UserName;
            dtpFechaAuditoria.Value = DateTime.Now;
        }

        private void SetModeNone()
        {
            _mode = EditMode.None;
            btnGuardar.Enabled = false;
            btnCancelar.Enabled = false;
            btnEliminar.Enabled = false;
            ToggleEditor(false);
        }

        private void SetModeNew()
        {
            _mode = EditMode.New;
            btnGuardar.Enabled = true;
            btnCancelar.Enabled = true;
            btnEliminar.Enabled = false;
            ToggleEditor(true);
            txtIdVenta.Focus();
        }

        private void SetModeEdit()
        {
            _mode = EditMode.Edit;
            btnGuardar.Enabled = true;
            btnCancelar.Enabled = true;
            btnEliminar.Enabled = true;
            ToggleEditor(true);
        }

        private void ToggleEditor(bool enabled)
        {
            txtIdVenta.Enabled = enabled;
            txtDireccionEnvio.Enabled = enabled;
            txtVehiculoAsignado.Enabled = enabled;
            txtCostoEnvio.Enabled = enabled;
            dtpFechaEnvio.Enabled = enabled;
            chkEstado.Enabled = enabled;

            txtUsuarioAuditoria.Enabled = false;
            dtpFechaAuditoria.Enabled = false;
        }

        private bool ValidateForm()
        {
            ValidationHelpers.Reset();
            _ep.Clear();

            ValidationHelpers.RequireInt(txtIdVenta, "IdVenta", allowZero: false);
            ValidationHelpers.Require(txtDireccionEnvio, "Dirección Envío");
            ValidationHelpers.Require(txtVehiculoAsignado, "Vehículo Asignado");
            ValidationHelpers.RequireDecimal(txtCostoEnvio, "Costo Envío", min: 0m);

            return ValidationHelpers.Show(_ep, this);
        }

        private void Save()
        {
            if (!ValidateForm()) return;

            try
            {
                int.TryParse(txtIdEnvio.Text, out var id);
                int.TryParse(txtIdVenta.Text, out var idVenta);
                decimal.TryParse(txtCostoEnvio.Text.Replace(',', '.'), NumberStyles.Number, CultureInfo.InvariantCulture, out var costo);

                var model = new Envio
                {
                    IdEnvio = id,
                    IdVenta = idVenta,
                    FechaEnvio = dtpFechaEnvio.Value,
                    DireccionEnvio = txtDireccionEnvio.Text.Trim(),
                    VehiculoAsignado = txtVehiculoAsignado.Text.Trim(),
                    CostoEnvio = costo,
                    Estado = chkEstado.Checked,
                    UsuarioAuditoria = Environment.UserName,
                    FechaAuditoria = DateTime.Now
                };

                if (_mode == EditMode.New || model.IdEnvio == 0)
                    _repo.Insertar(model);
                else
                    _repo.Actualizar(model);

                LoadData();
                ClearEditor();
                SetModeNone();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Delete()
        {
            if (!int.TryParse(txtIdEnvio.Text, out var id) || id <= 0)
            {
                MessageBox.Show("Selecciona un envío de la lista.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (MessageBox.Show("¿Eliminar este envío?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                _repo.Eliminar(id);
                LoadData();
                ClearEditor();
                SetModeNone();
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo eliminar: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void btnComprobanteEnvio_Click(object sender, EventArgs e)
        {
            if (dgv.CurrentRow == null)
            {
                MessageBox.Show("Seleccione un envío primero.");
                return;
            }

            int idEnvio = Convert.ToInt32(dgv.CurrentRow.Cells["IdEnvio"].Value);

            string carpeta = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "ComprobantesFerre502");
            Directory.CreateDirectory(carpeta);

            var service = new ComprobanteService();
            string rutaPdf = service.GenerarComprobanteEnvio(idEnvio, carpeta);

            MessageBox.Show("Guía de envío generada:\n" + rutaPdf, "OK", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
