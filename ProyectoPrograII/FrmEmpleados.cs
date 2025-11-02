using System;
using System.Globalization;
using System.Windows.Forms;
using Krypton.Toolkit;
using Entidades;
using Datos;

namespace ProyectoPrograII
{
    public partial class FrmEmpleados : KryptonForm
    {
        private enum EditMode { None, New, Edit }
        private EditMode _mode = EditMode.None;

        private readonly EmpleadoDatos _repo = new EmpleadoDatos();
        private readonly ErrorProvider _ep = new ErrorProvider();

        public FrmEmpleados()
        {
            InitializeComponent();

            _ep.BlinkStyle = ErrorBlinkStyle.NeverBlink;

            WireEvents();
            SetupGridColumns();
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

            txtTelefono.KeyPress += ValidationHelpers.DigitsOnly_KeyPress;
        }

        private void SetupGridColumns()
        {
            dgv.AutoGenerateColumns = false;
            dgv.Columns.Clear();

            dgv.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "IdEmpleado", HeaderText = "ID", Width = 70, Name = "IdEmpleado" });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Nombres", HeaderText = "Nombres", Width = 220, Name = "Nombres" });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Telefono", HeaderText = "Teléfono", Width = 110, Name = "Telefono" });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Correo", HeaderText = "Correo", Width = 180, Name = "Correo" });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Cargo", HeaderText = "Cargo", Width = 150, Name = "Cargo" });
            dgv.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "SalarioBase",
                HeaderText = "Salario",
                Width = 90,
                Name = "SalarioBase",
                DefaultCellStyle = new DataGridViewCellStyle { Format = "N2", Alignment = DataGridViewContentAlignment.MiddleRight }
            });
            dgv.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "FechaIngreso",
                HeaderText = "Ingreso",
                Width = 100,
                Name = "FechaIngreso",
                DefaultCellStyle = new DataGridViewCellStyle { Format = "yyyy-MM-dd" }
            });
            dgv.Columns.Add(new DataGridViewCheckBoxColumn { DataPropertyName = "Estado", HeaderText = "Activo", Width = 60, Name = "Estado" });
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
                var filtro = txtBuscar?.Text?.Trim() ?? "";
                dgv.DataSource = _repo.Listar(filtro);
                dgv.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar empleados: " + ex.Message,
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private Empleado GetSelected() => dgv.CurrentRow?.DataBoundItem as Empleado;

        private void LoadSelectedToEditor()
        {
            var emp = GetSelected();
            if (emp == null) return;

            txtId.Text = emp.IdEmpleado.ToString();
            txtNombres.Text = emp.Nombres ?? "";
            txtTelefono.Text = emp.Telefono ?? "";
            txtCorreo.Text = emp.Correo ?? "";
            txtCargo.Text = emp.Cargo ?? "";
            txtSalarioBase.Text = emp.SalarioBase.ToString("0.00");

            dtpFechaIngreso.Value =
                (emp.FechaIngreso < new DateTime(1753, 1, 1))
                ? DateTime.Now
                : emp.FechaIngreso;

            chkEstado.Checked = emp.Estado;

            txtUsuarioAuditoria.Text = string.IsNullOrWhiteSpace(emp.UsuarioAuditoria)
                ? Environment.UserName
                : emp.UsuarioAuditoria;

            dtpFechaAuditoria.Value =
                (emp.FechaAuditoria < new DateTime(1753, 1, 1))
                ? DateTime.Now
                : emp.FechaAuditoria;

            SetModeEdit();
        }

        private Empleado GetModelFromForm()
        {
            int.TryParse(txtId.Text, out var id);

            decimal.TryParse(
                txtSalarioBase.Text.Replace(',', '.'),
                NumberStyles.Number,
                CultureInfo.InvariantCulture,
                out var salario);

            var fechaIngreso = dtpFechaIngreso.Value;
            if (fechaIngreso < new DateTime(1753, 1, 1))
                fechaIngreso = DateTime.Now;

            var fechaAud = dtpFechaAuditoria.Value;
            if (fechaAud < new DateTime(1753, 1, 1))
                fechaAud = DateTime.Now;

            return new Empleado
            {
                IdEmpleado = id,
                Nombres = txtNombres.Text?.Trim() ?? "",
                Telefono = txtTelefono.Text?.Trim() ?? "",
                Correo = txtCorreo.Text?.Trim() ?? "",
                Cargo = txtCargo.Text?.Trim() ?? "",
                SalarioBase = salario,
                FechaIngreso = fechaIngreso,
                Estado = chkEstado.Checked,
                UsuarioAuditoria = Environment.UserName,
                FechaAuditoria = fechaAud
            };
        }

        private void ClearEditor()
        {
            _ep.Clear();

            txtId.Text = "0";
            txtNombres.Text = "";
            txtTelefono.Text = "";
            txtCorreo.Text = "";
            txtCargo.Text = "";
            txtSalarioBase.Text = "0.00";

            dtpFechaIngreso.Value = DateTime.Now;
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
            txtNombres.Focus();
        }

        private void SetModeEdit()
        {
            _mode = EditMode.Edit;
            btnGuardar.Enabled = true;
            btnCancelar.Enabled = true;
            btnEliminar.Enabled = true;
            ToggleEditor(true);
            txtNombres.Focus();
        }

        private void ToggleEditor(bool enabled)
        {
            txtNombres.Enabled = enabled;
            txtTelefono.Enabled = enabled;
            txtCorreo.Enabled = enabled;
            txtCargo.Enabled = enabled;
            txtSalarioBase.Enabled = enabled;
            dtpFechaIngreso.Enabled = enabled;
            chkEstado.Enabled = enabled;

            txtUsuarioAuditoria.Enabled = false;
            dtpFechaAuditoria.Enabled = false;
        }

        private bool ValidateForm()
        {
            ValidationHelpers.Reset();
            _ep.Clear();

            ValidationHelpers.Require(txtNombres, "Nombres");
            ValidationHelpers.MaxLen(txtNombres, 100, "Nombres");

            ValidationHelpers.Require(txtTelefono, "Teléfono");
            ValidationHelpers.MaxLen(txtTelefono, 20, "Teléfono");

            if (!string.IsNullOrWhiteSpace(txtCorreo.Text))
            {
                ValidationHelpers.Email(txtCorreo, "Correo");
                ValidationHelpers.MaxLen(txtCorreo, 100, "Correo");
            }

            ValidationHelpers.MaxLen(txtCargo, 50, "Cargo");

            bool salarioOk = decimal.TryParse(
                txtSalarioBase.Text.Replace(',', '.'),
                NumberStyles.Number,
                CultureInfo.InvariantCulture,
                out _);

            if (!salarioOk)
            {
                _ep.SetError(txtSalarioBase, "Salario Base no es un número válido.");
            }

            var fechaIng = dtpFechaIngreso.Value;
            if (fechaIng < new DateTime(1753, 1, 1))
            {
                _ep.SetError(dtpFechaIngreso, "Fecha de ingreso inválida.");
            }

            bool okHelpers = ValidationHelpers.Show(_ep, this);

            return okHelpers && salarioOk && fechaIng >= new DateTime(1753, 1, 1);
        }

        private void Save()
        {
            if (!ValidateForm()) return;

            try
            {
                var model = GetModelFromForm();

                if (_mode == EditMode.New || model.IdEmpleado == 0)
                    _repo.Insertar(model);
                else
                    _repo.Actualizar(model);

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
                MessageBox.Show("Selecciona un empleado de la lista.",
                                "Información",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information);
                return;
            }

            if (MessageBox.Show("¿Eliminar este empleado?",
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
                MessageBox.Show("No se pudo eliminar: " + ex.Message,
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
