using System;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;
using Krypton.Toolkit;
using Entidades;
using Datos;

namespace ProyectoPrograII
{
    public partial class FrmClientes : KryptonForm
    {
        private enum EditMode { None, New, Edit }
        private EditMode _mode = EditMode.None;

        private readonly ClienteDatos _repo = new ClienteDatos();
        private readonly ErrorProvider _ep = new ErrorProvider();

        public FrmClientes()
        {
            InitializeComponent();

            _ep.BlinkStyle = ErrorBlinkStyle.NeverBlink;

            WireEvents();
            SetupGrid();
            LoadCombos();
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

        private void LoadCombos()
        {
            cboDepartamento.Items.Clear();
            cboDepartamento.Items.AddRange(new object[]
            {
                "Guatemala",
                "Santa Rosa",
                "Escuintla",
                "Jalapa",
                "Jutiapa"
            });

            cboTipoCliente.Items.Clear();
            cboTipoCliente.Items.AddRange(new object[]
            {
                "Particular",
                "Contratista",
                "Empresa"
            });
        }

        private void SetupGrid()
        {
            dgv.AutoGenerateColumns = true;
            dgv.ReadOnly = true;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToDeleteRows = false;
        }

        private void LoadData()
        {
            try
            {
                var filtro = txtBuscar?.Text?.Trim() ?? "";
                var lista = _repo.Listar(filtro);
                dgv.DataSource = lista;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar clientes: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private Cliente GetSelected()
        {
            return dgv.CurrentRow?.DataBoundItem as Cliente;
        }

        private void LoadSelectedToEditor()
        {
            var c = GetSelected();
            if (c == null) return;
            SetModelToForm(c);
            SetModeEdit();
        }

        private static int GetId(object obj)
        {
            if (obj == null) return 0;

            var t = obj.GetType();
            var p = t.GetProperty("IdCliente",
                    BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase);

            if (p == null) return 0;

            var val = p.GetValue(obj);
            if (val == null) return 0;

            int.TryParse(val.ToString(), out var id);
            return id;
        }

        private void SetModelToForm(Cliente c)
        {
            txtId.Text = c.IdCliente.ToString();

            txtNombre.Text = c.Nombres ?? "";
            txtTelefono.Text = c.Telefono ?? "";
            txtNit.Text = c.Nit ?? "";
            txtDireccion.Text = c.Direccion ?? "";

            cboDepartamento.Text = c.Departamento ?? "";
            cboTipoCliente.Text = c.TipoCliente ?? "";
            chkEstado.Checked = c.Estado;

            txtUsuarioAuditoria.Text = string.IsNullOrWhiteSpace(c.UsuarioAuditoria)
                ? Environment.UserName
                : c.UsuarioAuditoria;

            dtpFechaAuditoria.Value = c.FechaAuditoria;
        }

        private Cliente GetModelFromForm()
        {
            var c = new Cliente();

            if (int.TryParse(txtId.Text, out var id) && id > 0)
                c.IdCliente = id;

            c.Nombres = txtNombre.Text?.Trim();
            c.Telefono = txtTelefono.Text?.Trim();
            c.Nit = txtNit.Text?.Trim();
            c.Direccion = txtDireccion.Text?.Trim();
            c.Departamento = cboDepartamento.Text?.Trim();
            c.TipoCliente = cboTipoCliente.Text?.Trim();
            c.Estado = chkEstado.Checked;

            c.UsuarioAuditoria = txtUsuarioAuditoria.Text?.Trim();
            c.FechaAuditoria = dtpFechaAuditoria.Value;

            return c;
        }

        private void ClearEditor()
        {
            _ep.Clear();

            txtId.Text = "0";
            txtNombre.Text = "";
            txtTelefono.Text = "";
            txtNit.Text = "";
            txtDireccion.Text = "";

            cboDepartamento.SelectedIndex = -1;
            cboTipoCliente.SelectedIndex = -1;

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
            txtNombre.Focus();
        }

        private void ToggleEditor(bool enabled)
        {
            txtNombre.Enabled = enabled;
            txtTelefono.Enabled = enabled;
            txtNit.Enabled = enabled;
            txtDireccion.Enabled = enabled;
            cboDepartamento.Enabled = enabled;
            cboTipoCliente.Enabled = enabled;
            chkEstado.Enabled = enabled;
            txtUsuarioAuditoria.Enabled = enabled;
            dtpFechaAuditoria.Enabled = enabled;
        }

        private bool ValidateForm()
        {
            ValidationHelpers.Reset();
            _ep.Clear();

            ValidationHelpers.Require(txtNombre, "Nombre");
            ValidationHelpers.Require(txtTelefono, "Teléfono");
            ValidationHelpers.Require(txtNit, "NIT");

            ValidationHelpers.RequireCombo(cboDepartamento, "Departamento");
            ValidationHelpers.RequireCombo(cboTipoCliente, "Tipo de Cliente");

            return ValidationHelpers.Show(_ep, this);
        }

        private void Save()
        {
            if (!ValidateForm()) return;

            try
            {
                var model = GetModelFromForm();
                var id = GetId(model);

                if (_mode == EditMode.New || id == 0)
                {
                    _repo.Insertar(model);
                }
                else
                {
                    _repo.Actualizar(model);
                }

                LoadData();
                ClearEditor();
                SetModeNone();
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo guardar: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Delete()
        {
            if (!int.TryParse(txtId.Text, out var id) || id <= 0)
            {
                MessageBox.Show(
                    "Selecciona un cliente de la lista.",
                    "Información",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
                return;
            }

            if (MessageBox.Show(
                    "¿Eliminar este cliente?",
                    "Confirmar",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                ) != DialogResult.Yes)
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
                MessageBox.Show("No se pudo eliminar: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
