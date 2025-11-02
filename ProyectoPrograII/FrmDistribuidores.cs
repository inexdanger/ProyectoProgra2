using System;
using System.Windows.Forms;
using Krypton.Toolkit;
using Entidades;
using Datos;

namespace ProyectoPrograII
{
    public partial class FrmDistribuidores : KryptonForm
    {
        private enum EditMode { None, New, Edit }
        private EditMode _mode = EditMode.None;

        private readonly DistribuidorDatos _repo = new DistribuidorDatos();
        private readonly ErrorProvider _ep = new ErrorProvider();

        public FrmDistribuidores()
        {
            InitializeComponent();

            _ep.BlinkStyle = ErrorBlinkStyle.NeverBlink;

            WireEvents();
            SetupGrid();
            LoadData();
            SetModeNone();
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

            txtTelefono.KeyPress += ValidationHelpers.DigitsOnly_KeyPress;
        }

        private void SetupGrid()
        {
            dgv.AutoGenerateColumns = false;
            dgv.ReadOnly = true;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToDeleteRows = false;
            dgv.Columns.Clear();

            dgv.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "IdDistribuidor", HeaderText = "ID", Width = 60, Name = "IdDistribuidor" });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Nombre", HeaderText = "Nombre", Width = 200, Name = "Nombre" });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Telefono", HeaderText = "Teléfono", Width = 110, Name = "Telefono" });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Correo", HeaderText = "Correo", Width = 180, Name = "Correo" });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Direccion", HeaderText = "Dirección", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill, Name = "Direccion" });
            dgv.Columns.Add(new DataGridViewCheckBoxColumn { DataPropertyName = "Estado", HeaderText = "Activo", Width = 70, Name = "Estado" });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "UsuarioAuditoria", HeaderText = "UsrAud", Width = 90, Name = "UsuarioAuditoria" });
            dgv.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "FechaAuditoria",
                HeaderText = "FecAud",
                Width = 130,
                Name = "FechaAuditoria",
                DefaultCellStyle = new DataGridViewCellStyle { Format = "yyyy-MM-dd HH:mm" }
            });
        }

        private void LoadData()
        {
            try
            {
                string filtro = txtBuscar?.Text?.Trim() ?? "";
                dgv.DataSource = _repo.Listar(filtro);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar distribuidores:\n" + ex.Message,
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private Distribuidor GetSelected()
        {
            return dgv.CurrentRow?.DataBoundItem as Distribuidor;
        }

        private void LoadSelectedToEditor()
        {
            var d = GetSelected();
            if (d == null) return;

            txtId.Text = d.IdDistribuidor.ToString();
            txtNombre.Text = d.Nombre ?? "";
            txtTelefono.Text = d.Telefono ?? "";
            txtCorreo.Text = d.Correo ?? "";
            txtDireccion.Text = d.Direccion ?? "";
            chkEstado.Checked = d.Estado;
            txtUsuarioAuditoria.Text = string.IsNullOrEmpty(d.UsuarioAuditoria)
                ? Environment.UserName
                : d.UsuarioAuditoria;
            dtpFechaAuditoria.Value = d.FechaAuditoria == default ? DateTime.Now : d.FechaAuditoria;

            SetModeEdit();
        }

        private void ClearEditor()
        {
            _ep.Clear();

            txtId.Text = "0";
            txtNombre.Text = "";
            txtTelefono.Text = "";
            txtCorreo.Text = "";
            txtDireccion.Text = "";
            chkEstado.Checked = true;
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
            txtNombre.Focus();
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
            txtNombre.Enabled = enabled;
            txtTelefono.Enabled = enabled;
            txtCorreo.Enabled = enabled;
            txtDireccion.Enabled = enabled;
            chkEstado.Enabled = enabled;

            txtUsuarioAuditoria.Enabled = false;
            dtpFechaAuditoria.Enabled = false;
        }

        private bool ValidateForm()
        {
            ValidationHelpers.Reset();
            _ep.Clear();

            ValidationHelpers.Require(txtNombre, "Nombre");
            ValidationHelpers.MaxLen(txtNombre, 100, "Nombre");

            ValidationHelpers.Require(txtTelefono, "Teléfono");
            ValidationHelpers.MaxLen(txtTelefono, 20, "Teléfono");

            ValidationHelpers.Email(txtCorreo, "Correo");
            ValidationHelpers.MaxLen(txtCorreo, 100, "Correo");

            ValidationHelpers.MaxLen(txtDireccion, 150, "Dirección");

            return ValidationHelpers.Show(_ep, this);
        }

        private void Save()
        {
            if (!ValidateForm()) return;

            try
            {
                var model = new Distribuidor
                {
                    IdDistribuidor = int.TryParse(txtId.Text, out var id) ? id : 0,
                    Nombre = txtNombre.Text?.Trim() ?? "",
                    Telefono = txtTelefono.Text?.Trim() ?? "",
                    Correo = txtCorreo.Text?.Trim() ?? "",
                    Direccion = txtDireccion.Text?.Trim() ?? "",
                    Estado = chkEstado.Checked,
                    UsuarioAuditoria = Environment.UserName,
                    FechaAuditoria = DateTime.Now
                };

                if (_mode == EditMode.New || model.IdDistribuidor == 0)
                    _repo.Insertar(model);
                else
                    _repo.Actualizar(model);

                LoadData();
                ClearEditor();
                SetModeNone();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar distribuidor:\n" + ex.Message,
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Delete()
        {
            if (!int.TryParse(txtId.Text, out var id) || id <= 0)
            {
                MessageBox.Show("Selecciona un distribuidor de la lista.",
                                "Atención",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information);
                return;
            }

            if (MessageBox.Show("¿Deseas eliminar este distribuidor?",
                                "Confirmar",
                                MessageBoxButtons.YesNo,
                                MessageBoxIcon.Question) != DialogResult.Yes)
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
                MessageBox.Show("Error al eliminar distribuidor:\n" + ex.Message,
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
