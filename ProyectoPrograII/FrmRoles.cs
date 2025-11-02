using System;
using System.Data.SqlClient;
using System.Windows.Forms;
using Krypton.Toolkit;
using Entidades;
using Datos;

namespace ProyectoPrograII
{
    public partial class FrmRoles : KryptonForm
    {
        private enum EditMode { None, New, Edit }
        private EditMode _mode = EditMode.None;

        private readonly RolDatos _repo = new RolDatos();
        private readonly ErrorProvider _ep = new ErrorProvider();

        public FrmRoles()
        {
            InitializeComponent();

            _ep.BlinkStyle = ErrorBlinkStyle.NeverBlink;

            txtNombreRol.MaxLength = 50;
            txtDescripcion.MaxLength = 100;
            txtUsuarioAuditoria.MaxLength = 50;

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

            dgv.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "IdRol", HeaderText = "ID", Width = 70 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "NombreRol", HeaderText = "Rol", Width = 160 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Descripcion", HeaderText = "Descripción", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
            dgv.Columns.Add(new DataGridViewCheckBoxColumn { DataPropertyName = "Estado", HeaderText = "Activo", Width = 60 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "UsuarioAuditoria", HeaderText = "UsrAud", Width = 80 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "FechaAuditoria",
                HeaderText = "FecAud",
                Width = 140,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "yyyy-MM-dd HH:mm" }
            });
        }

        private void LoadData()
        {
            try
            {
                var filtro = txtBuscar?.Text?.Trim() ?? "";
                dgv.DataSource = _repo.Listar(filtro);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar roles: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private Rol GetSelected() => dgv.CurrentRow?.DataBoundItem as Rol;

        private void LoadSelectedToEditor()
        {
            var r = GetSelected();
            if (r == null) return;
            SetModelToForm(r);
            SetModeEdit();
        }

        private void SetModelToForm(Rol r)
        {
            _ep.Clear();

            txtId.Text = r.IdRol.ToString();
            txtNombreRol.Text = r.NombreRol;
            txtDescripcion.Text = r.Descripcion;
            chkEstado.Checked = r.Estado;

            txtUsuarioAuditoria.Text = r.UsuarioAuditoria;
            dtpFechaAuditoria.Value = r.FechaAuditoria == default ? DateTime.Now : r.FechaAuditoria;
        }

        private Rol GetModelFromForm()
        {
            int.TryParse(txtId.Text, out var id);

            return new Rol
            {
                IdRol = id,
                NombreRol = txtNombreRol.Text?.Trim(),
                Descripcion = txtDescripcion.Text?.Trim(),
                Estado = chkEstado.Checked,

                UsuarioAuditoria = Sesion.UsuarioActual?.NombreUsuario ?? Environment.UserName,
                FechaAuditoria = DateTime.Now
            };
        }

        private void ClearEditor()
        {
            _ep.Clear();

            txtId.Text = "0";
            txtNombreRol.Text = "";
            txtDescripcion.Text = "";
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
            txtNombreRol.Focus();
        }

        private void SetModeEdit()
        {
            _mode = EditMode.Edit;
            btnGuardar.Enabled = true;
            btnCancelar.Enabled = true;
            btnEliminar.Enabled = true;
            ToggleEditor(true);
            txtNombreRol.Focus();
        }

        private void ToggleEditor(bool enabled)
        {
            txtNombreRol.Enabled = enabled;
            txtDescripcion.Enabled = enabled;
            chkEstado.Enabled = enabled;

            txtUsuarioAuditoria.Enabled = false;
            dtpFechaAuditoria.Enabled = false;
        }

        private bool ValidateForm()
        {
            ValidationHelpers.Reset();
            _ep.Clear();

            ValidationHelpers.Require(txtNombreRol, "Nombre del rol");

            ValidationHelpers.MaxLen(txtNombreRol, 50, "Nombre del rol");
            ValidationHelpers.MaxLen(txtDescripcion, 100, "Descripción");

            if (!ValidationHelpers.Show(_ep, this))
                return false;

            return true;
        }

        private void Save()
        {
            if (!ValidateForm()) return;

            try
            {
                var model = GetModelFromForm();

                if (_mode == EditMode.New || model.IdRol == 0)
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

                if (msg.IndexOf("UQ_Roles_NombreRol", StringComparison.OrdinalIgnoreCase) >= 0)
                    MessageBox.Show("Ya existe un rol con ese nombre.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                else if (msg.IndexOf("CHECK", StringComparison.OrdinalIgnoreCase) >= 0 ||
                         msg.IndexOf("constraint", StringComparison.OrdinalIgnoreCase) >= 0)
                    MessageBox.Show("Algunos valores no cumplen las reglas de la base de datos.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                else
                    MessageBox.Show("No se pudo guardar: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
                MessageBox.Show("Selecciona un rol de la lista.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (MessageBox.Show("¿Eliminar este rol?", "Confirmar",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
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
                    MessageBox.Show("No se puede eliminar: el rol está asignado a usuarios.", "Restricción", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
