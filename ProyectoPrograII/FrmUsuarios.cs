using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using Krypton.Toolkit;
using Entidades;
using Datos;

namespace ProyectoPrograII
{
    public partial class FrmUsuarios : KryptonForm
    {
        private enum EditMode { None, New, Edit }
        private EditMode _mode = EditMode.None;

        private readonly UsuarioDatos _repo = new UsuarioDatos();
        private readonly ErrorProvider _ep = new ErrorProvider();

        public FrmUsuarios()
        {
            InitializeComponent();

            _ep.BlinkStyle = ErrorBlinkStyle.NeverBlink;

            txtNombreUsuario.MaxLength = 50;
            txtClave.MaxLength = 100;
            txtUsuarioAuditoria.MaxLength = 50;

            txtIdEmpleado.KeyPress += ValidationHelpers.DigitsOnly_KeyPress;
            txtIdRol.KeyPress += ValidationHelpers.DigitsOnly_KeyPress;

            WireEvents();
            SetupGridColumns();
            LoadData();
            SetModeNone();
        }

        private void WireEvents()
        {
            btnRefrescar.Click += (s, e) => { LoadData(); SetModeNone(); };
            btnNuevo.Click += (s, e) => { ClearEditor(); SetModeNew(); };
            txtBuscar.TextChanged += (s, e) => LoadData();

            dgv.CellClick += (s, e) => LoadSelectedToEditor();
            dgv.CellDoubleClick += (s, e) => { LoadSelectedToEditor(); SetModeEdit(); };

            btnGuardar.Click += (s, e) => Save();
            btnCancelar.Click += (s, e) => { ClearEditor(); SetModeNone(); };
            btnEliminar.Click += (s, e) => Delete();
        }

        private void SetupGridColumns()
        {
            dgv.AutoGenerateColumns = false;
            dgv.Columns.Clear();

            dgv.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "IdUsuario", HeaderText = "ID", Width = 70 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "IdEmpleado", HeaderText = "Empleado", Width = 90 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "IdRol", HeaderText = "Rol", Width = 70 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "NombreUsuario", HeaderText = "Usuario", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Clave", HeaderText = "Clave", Width = 120 });
            dgv.Columns.Add(new DataGridViewCheckBoxColumn { DataPropertyName = "Estado", HeaderText = "Activo", Width = 60 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "UsuarioAuditoria", HeaderText = "UsrAud", Width = 80 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "FechaAuditoria", HeaderText = "FecAud", Width = 140, DefaultCellStyle = new DataGridViewCellStyle { Format = "yyyy-MM-dd HH:mm" } });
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
                MessageBox.Show("Error al cargar usuarios: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private Usuario GetSelected() => dgv.CurrentRow?.DataBoundItem as Usuario;

        private void LoadSelectedToEditor()
        {
            var u = GetSelected();
            if (u == null) return;
            SetModelToForm(u);
            SetModeEdit();
        }

        private void SetModelToForm(Usuario u)
        {
            txtId.Text = u.IdUsuario.ToString();
            txtIdEmpleado.Text = u.IdEmpleado.ToString();
            txtIdRol.Text = u.IdRol.ToString();
            txtNombreUsuario.Text = u.NombreUsuario;
            txtClave.Text = u.Clave;
            chkEstado.Checked = u.Estado;
            txtUsuarioAuditoria.Text = u.UsuarioAuditoria;
            dtpFechaAuditoria.Value = u.FechaAuditoria == default ? DateTime.Now : u.FechaAuditoria;
        }

        private Usuario GetModelFromForm()
        {
            int.TryParse(txtId.Text, out var id);
            int.TryParse(txtIdEmpleado.Text, out var idEmp);
            int.TryParse(txtIdRol.Text, out var idRol);

            return new Usuario
            {
                IdUsuario = id,
                IdEmpleado = idEmp,
                IdRol = idRol,
                NombreUsuario = txtNombreUsuario.Text?.Trim(),
                Clave = txtClave.Text?.Trim(),
                Estado = chkEstado.Checked,
                UsuarioAuditoria = Sesion.UsuarioActual?.NombreUsuario ?? Environment.UserName,
                FechaAuditoria = DateTime.Now
            };
        }

        private void ClearEditor()
        {
            _ep.Clear();

            txtId.Text = "0";
            txtIdEmpleado.Text = "";
            txtIdRol.Text = "";
            txtNombreUsuario.Text = "";
            txtClave.Text = "";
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
            txtNombreUsuario.Focus();
        }

        private void SetModeEdit()
        {
            _mode = EditMode.Edit;
            btnGuardar.Enabled = true;
            btnCancelar.Enabled = true;
            btnEliminar.Enabled = true;
            ToggleEditor(true);
            txtNombreUsuario.Focus();
        }

        private void ToggleEditor(bool enabled)
        {
            txtIdEmpleado.Enabled = enabled;
            txtIdRol.Enabled = enabled;
            txtNombreUsuario.Enabled = enabled;
            txtClave.Enabled = enabled;
            chkEstado.Enabled = enabled;
            txtUsuarioAuditoria.Enabled = false;
            dtpFechaAuditoria.Enabled = false;
        }

        private bool ValidateForm()
        {
            ValidationHelpers.Reset();

            ValidationHelpers.Require(txtNombreUsuario, "Nombre de usuario");
            ValidationHelpers.Require(txtClave, "Clave");

            if (!string.IsNullOrWhiteSpace(txtIdEmpleado.Text))
                ValidationHelpers.RequireInt(txtIdEmpleado, "IdEmpleado", allowZero: false);
            if (!string.IsNullOrWhiteSpace(txtIdRol.Text))
                ValidationHelpers.RequireInt(txtIdRol, "IdRol", allowZero: false);

            ValidationHelpers.MaxLen(txtNombreUsuario, 50, "Nombre de usuario");
            ValidationHelpers.MaxLen(txtClave, 100, "Clave");

            return ValidationHelpers.Show(_ep, this);
        }

        private void Save()
        {
            if (!ValidateForm()) return;

            try
            {
                var model = GetModelFromForm();

                if (_mode == EditMode.New || model.IdUsuario == 0)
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
                if (msg.IndexOf("UX_Usuarios_NombreUsuario", StringComparison.OrdinalIgnoreCase) >= 0 ||
                    msg.IndexOf("UQ_Usuarios_NombreUsuario", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    MessageBox.Show("El nombre de usuario ya existe. Elige otro.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else if (msg.IndexOf("CHECK", StringComparison.OrdinalIgnoreCase) >= 0 ||
                         msg.IndexOf("constraint", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    MessageBox.Show("Algunos valores no cumplen las reglas de la base de datos.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    MessageBox.Show("No se pudo guardar: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo guardar: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Delete()
        {
            int.TryParse(txtId.Text, out var id);
            if (id <= 0)
            {
                MessageBox.Show("Selecciona un usuario de la lista.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (MessageBox.Show("¿Eliminar este usuario?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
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
                if (ex.Message.IndexOf("REFERENCE constraint", StringComparison.OrdinalIgnoreCase) >= 0)
                    MessageBox.Show("No se puede eliminar porque está referenciado por otros registros.", "Restricción", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                else
                    MessageBox.Show("No se pudo eliminar: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo eliminar: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
