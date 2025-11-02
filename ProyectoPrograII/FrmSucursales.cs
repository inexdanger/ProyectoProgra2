using System;
using System.Data.SqlClient;
using System.Windows.Forms;
using Krypton.Toolkit;
using Entidades;
using Datos;

namespace ProyectoPrograII
{
    public partial class FrmSucursales : KryptonForm
    {
        private enum EditMode { None, New, Edit }
        private EditMode _mode = EditMode.None;

        private readonly SucursalDatos _repo = new SucursalDatos();
        private readonly ErrorProvider _ep = new ErrorProvider();

        public FrmSucursales()
        {
            InitializeComponent();

            _ep.BlinkStyle = ErrorBlinkStyle.NeverBlink;

            txtNombreSucursal.MaxLength = 100;
            txtDireccion.MaxLength = 150;
            txtTelefono.MaxLength = 20;
            txtCorreo.MaxLength = 100;
            txtCodigoPostal.MaxLength = 20;
            txtUsuarioAuditoria.MaxLength = 50;

            txtTelefono.KeyPress += ValidationHelpers.DigitsOnly_KeyPress;

            txtUsuarioAuditoria.Enabled = false;
            dtpFechaAuditoria.Enabled = false;

            var min = new DateTime(1753, 1, 1);
            if (dtpFechaAuditoria.MinDate < min)
                dtpFechaAuditoria.MinDate = min;

            WireEvents();
            SetupGridColumns();
            LoadData();
            SetModeNone();
            ClearEditor();
        }

        private void WireEvents()
        {
            btnRefrescar.Click += (s, e) =>
            {
                LoadData();
                SetModeNone();
                _ep.Clear();
            };

            btnNuevo.Click += (s, e) =>
            {
                ClearEditor();
                SetModeNew();
            };

            txtBuscar.TextChanged += (s, e) => LoadData();

            dgv.CellClick += (s, e) => LoadSelectedToEditor();
            dgv.CellDoubleClick += (s, e) =>
            {
                LoadSelectedToEditor();
                SetModeEdit();
            };

            btnGuardar.Click += (s, e) => Save();
            btnCancelar.Click += (s, e) =>
            {
                ClearEditor();
                SetModeNone();
            };
            btnEliminar.Click += (s, e) => Delete();
        }

        private void SetupGridColumns()
        {
            dgv.AutoGenerateColumns = false;
            dgv.Columns.Clear();

            dgv.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "IdSucursal",
                HeaderText = "ID",
                Width = 70,
                Name = "IdSucursal"
            });

            dgv.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "NombreSucursal",
                HeaderText = "Sucursal",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                Name = "NombreSucursal"
            });

            dgv.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Direccion",
                HeaderText = "Dirección",
                Width = 180,
                Name = "Direccion"
            });

            dgv.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Telefono",
                HeaderText = "Teléfono",
                Width = 110,
                Name = "Telefono"
            });

            dgv.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Correo",
                HeaderText = "Correo",
                Width = 160,
                Name = "Correo"
            });

            dgv.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "CodigoPostal",
                HeaderText = "Cód. Postal",
                Width = 90,
                Name = "CodigoPostal"
            });

            dgv.Columns.Add(new DataGridViewCheckBoxColumn
            {
                DataPropertyName = "Estado",
                HeaderText = "Activo",
                Width = 60,
                Name = "Estado"
            });

            dgv.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "UsuarioAuditoria",
                HeaderText = "UsrAud",
                Width = 80,
                Name = "UsuarioAuditoria"
            });

            dgv.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "FechaAuditoria",
                HeaderText = "FecAud",
                Width = 140,
                Name = "FechaAuditoria",
                DefaultCellStyle = new DataGridViewCellStyle { Format = "yyyy-MM-dd HH:mm" }
            });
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
                MessageBox.Show(
                    "Error al cargar sucursales: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private Sucursal GetSelected() => dgv.CurrentRow?.DataBoundItem as Sucursal;

        private void LoadSelectedToEditor()
        {
            var s = GetSelected();
            if (s == null) return;

            SetModelToForm(s);
            SetModeEdit();
        }

        private void SetModelToForm(Sucursal s)
        {
            _ep.Clear();

            txtId.Text = s.IdSucursal.ToString();
            txtNombreSucursal.Text = s.NombreSucursal;
            txtDireccion.Text = s.Direccion;
            txtTelefono.Text = s.Telefono;
            txtCorreo.Text = s.Correo;
            txtCodigoPostal.Text = s.CodigoPostal;
            chkEstado.Checked = s.Estado;

            txtUsuarioAuditoria.Text = string.IsNullOrWhiteSpace(s.UsuarioAuditoria)
                ? (Sesion.UsuarioActual?.NombreUsuario ?? Environment.UserName)
                : s.UsuarioAuditoria;

            var min = new DateTime(1753, 1, 1);
            dtpFechaAuditoria.Value =
                (s.FechaAuditoria == default || s.FechaAuditoria < min)
                ? DateTime.Now
                : s.FechaAuditoria;
        }

        private Sucursal GetModelFromForm()
        {
            int.TryParse(txtId.Text, out var id);

            return new Sucursal
            {
                IdSucursal = id,
                NombreSucursal = txtNombreSucursal.Text?.Trim(),
                Direccion = txtDireccion.Text?.Trim(),
                Telefono = txtTelefono.Text?.Trim(),
                Correo = txtCorreo.Text?.Trim(),
                CodigoPostal = txtCodigoPostal.Text?.Trim(),
                Estado = chkEstado.Checked,

                UsuarioAuditoria = Sesion.UsuarioActual?.NombreUsuario ?? Environment.UserName,
                FechaAuditoria = DateTime.Now
            };
        }

        private void ClearEditor()
        {
            _ep.Clear();

            txtId.Text = "0";
            txtNombreSucursal.Text = "";
            txtDireccion.Text = "";
            txtTelefono.Text = "";
            txtCorreo.Text = "";
            txtCodigoPostal.Text = "";
            chkEstado.Checked = true;

            txtUsuarioAuditoria.Text = Sesion.UsuarioActual?.NombreUsuario ?? Environment.UserName;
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
            txtNombreSucursal.Focus();
        }

        private void SetModeEdit()
        {
            _mode = EditMode.Edit;
            btnGuardar.Enabled = true;
            btnCancelar.Enabled = true;
            btnEliminar.Enabled = true;
            ToggleEditor(true);
            txtNombreSucursal.Focus();
        }

        private void ToggleEditor(bool enabled)
        {
            txtNombreSucursal.Enabled = enabled;
            txtDireccion.Enabled = enabled;
            txtTelefono.Enabled = enabled;
            txtCorreo.Enabled = enabled;
            txtCodigoPostal.Enabled = enabled;
            chkEstado.Enabled = enabled;

            txtUsuarioAuditoria.Enabled = false;
            dtpFechaAuditoria.Enabled = false;
        }

        private bool ValidateForm()
        {
            ValidationHelpers.Reset();
            _ep.Clear();

            ValidationHelpers.Require(txtNombreSucursal, "Nombre de la sucursal");

            ValidationHelpers.MaxLen(txtNombreSucursal, 100, "Nombre de la sucursal");
            ValidationHelpers.MaxLen(txtDireccion, 150, "Dirección");
            ValidationHelpers.MaxLen(txtTelefono, 20, "Teléfono");
            ValidationHelpers.MaxLen(txtCorreo, 100, "Correo");
            ValidationHelpers.MaxLen(txtCodigoPostal, 20, "Código Postal");

            ValidationHelpers.Email(txtCorreo, "Correo");

            var ok = ValidationHelpers.Show(_ep, this);
            return ok;
        }

        private void Save()
        {
            if (!ValidateForm()) return;

            try
            {
                var model = GetModelFromForm();

                if (_mode == EditMode.New || model.IdSucursal == 0)
                    _repo.Insertar(model);
                else
                    _repo.Actualizar(model);

                LoadData();
                ClearEditor();
                SetModeNone();
            }
            catch (SqlException ex)
            {
                var msg = ex.Message;

                if (msg.IndexOf("REFERENCE", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    MessageBox.Show(
                        "No se pudo guardar por conflicto de referencia. Verifica datos relacionados.",
                        "Restricción",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
                else if (msg.IndexOf("UNIQUE", StringComparison.OrdinalIgnoreCase) >= 0 ||
                         msg.IndexOf("IX_", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    MessageBox.Show(
                        "Ya existe una sucursal con ese nombre.",
                        "Duplicado",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
                else if (msg.IndexOf("CHECK", StringComparison.OrdinalIgnoreCase) >= 0 ||
                         msg.IndexOf("constraint", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    MessageBox.Show(
                        "Algunos valores no cumplen las reglas de la base de datos.",
                        "Validación",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
                else
                {
                    MessageBox.Show(
                        "No se pudo guardar: " + ex.Message,
                        "Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "No se pudo guardar: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void Delete()
        {
            if (!int.TryParse(txtId.Text, out var id) || id <= 0)
            {
                MessageBox.Show(
                    "Selecciona una sucursal de la lista.",
                    "Información",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            if (MessageBox.Show(
                "¿Eliminar esta sucursal?",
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
            catch (SqlException ex)
            {
                if (ex.Message.IndexOf("REFERENCE", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    MessageBox.Show(
                        "No se puede eliminar porque la sucursal está en uso (Inventarios / Ventas).",
                        "Restricción",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
                else
                {
                    MessageBox.Show(
                        "No se pudo eliminar: " + ex.Message,
                        "Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "No se pudo eliminar: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}
