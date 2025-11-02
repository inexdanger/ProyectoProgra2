using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using Krypton.Toolkit;
using Entidades;
using Datos;

namespace ProyectoPrograII
{
    public partial class FrmDetalleEnvio : KryptonForm
    {
        private enum EditMode { None, New, Edit }
        private EditMode _mode = EditMode.None;

        private readonly DetalleEnvioDatos _repo = new DetalleEnvioDatos();
        private readonly Conexion _cn = new Conexion();

        public FrmDetalleEnvio()
        {
            InitializeComponent();
            WireEvents();
            SetupGridColumns();
            LoadCombos();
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

            txtCantidad.KeyPress += ValidationHelpers.DigitsOnly_KeyPress;
            txtCostoUnitario.KeyPress += ValidationHelpers.DecimalOnly_KeyPress;
        }

        private void LoadCombos()
        {
            try
            {
                using (var cmd = new SqlCommand(
                    "SELECT IdEnvio, CONVERT(varchar(10), IdEnvio) + ' - ' + Destino AS Nombre FROM Envios",
                    _cn.MtdAbrirConexion()))
                using (var dr = cmd.ExecuteReader())
                {
                    var dt = new DataTable();
                    dt.Load(dr);

                    cboIdEnvio.DataSource = dt;
                    cboIdEnvio.DisplayMember = "Nombre";
                    cboIdEnvio.ValueMember = "IdEnvio";
                }

                using (var cmd2 = new SqlCommand(
                    "SELECT IdMaterial, Nombre FROM Materiales",
                    _cn.MtdAbrirConexion()))
                using (var dr2 = cmd2.ExecuteReader())
                {
                    var dt2 = new DataTable();
                    dt2.Load(dr2);

                    cboIdMaterial.DataSource = dt2;
                    cboIdMaterial.DisplayMember = "Nombre";
                    cboIdMaterial.ValueMember = "IdMaterial";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar combos: " + ex.Message,
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _cn.MtdCerrarConexion();
            }
        }

        private void SetupGridColumns()
        {
            dgv.AutoGenerateColumns = false;
            dgv.Columns.Clear();

            dgv.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "IdDetalleEnvio",
                HeaderText = "ID",
                Width = 70
            });
            dgv.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "IdEnvio",
                HeaderText = "Envío",
                Width = 90
            });
            dgv.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "IdMaterial",
                HeaderText = "Material",
                Width = 90
            });
            dgv.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Cantidad",
                HeaderText = "Cantidad",
                Width = 80
            });
            dgv.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "CostoUnitario",
                HeaderText = "Costo Unit.",
                Width = 90,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "N2" }
            });
            dgv.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "CostoTotal",
                HeaderText = "Costo Total",
                Width = 90,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "N2" }
            });
            dgv.Columns.Add(new DataGridViewCheckBoxColumn
            {
                DataPropertyName = "Estado",
                HeaderText = "Activo",
                Width = 60
            });
            dgv.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "UsuarioAuditoria",
                HeaderText = "UsrAud",
                Width = 80
            });
            dgv.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "FechaAuditoria",
                HeaderText = "FecAud",
                Width = 120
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
                MessageBox.Show("Error al cargar detalles de envío: " + ex.Message,
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private DetalleEnvio GetSelected()
        {
            return dgv.CurrentRow?.DataBoundItem as DetalleEnvio;
        }

        private void LoadSelectedToEditor()
        {
            var d = GetSelected();
            if (d == null) return;
            SetModelToForm(d);
            SetModeEdit();
        }

        private void SetModelToForm(DetalleEnvio d)
        {
            txtId.Text = d.IdDetalleEnvio.ToString();
            cboIdEnvio.SelectedValue = d.IdEnvio;
            cboIdMaterial.SelectedValue = d.IdMaterial;
            txtCantidad.Text = d.Cantidad.ToString();
            txtCostoUnitario.Text = d.CostoUnitario.ToString("0.00");
            txtCostoTotal.Text = d.CostoTotal.ToString("0.00");
            chkEstado.Checked = d.Estado;
            txtUsuarioAuditoria.Text = d.UsuarioAuditoria;
            dtpFechaAuditoria.Value = d.FechaAuditoria == default ? DateTime.Now : d.FechaAuditoria;
        }

        private DetalleEnvio GetModelFromForm()
        {
            int.TryParse(txtId.Text, out var id);
            int.TryParse(cboIdEnvio.SelectedValue?.ToString(), out var idEnvio);
            int.TryParse(cboIdMaterial.SelectedValue?.ToString(), out var idMaterial);
            int.TryParse(txtCantidad.Text, out var cantidad);
            decimal.TryParse(txtCostoUnitario.Text, out var costoUnitario);

            if (cantidad < 0) cantidad = 0;
            if (costoUnitario < 0) costoUnitario = 0;

            var costoTotalCalc = cantidad * costoUnitario;

            txtCostoTotal.Text = costoTotalCalc.ToString("0.00");

            return new DetalleEnvio
            {
                IdDetalleEnvio = id,
                IdEnvio = idEnvio,
                IdMaterial = idMaterial,
                Cantidad = cantidad,
                CostoUnitario = costoUnitario,
                CostoTotal = costoTotalCalc,
                Estado = chkEstado.Checked,
                UsuarioAuditoria = txtUsuarioAuditoria.Text?.Trim(),
                FechaAuditoria = dtpFechaAuditoria.Value
            };
        }

        private void ClearEditor()
        {
            txtId.Text = "0";
            if (cboIdEnvio.Items.Count > 0) cboIdEnvio.SelectedIndex = 0; else cboIdEnvio.SelectedIndex = -1;
            if (cboIdMaterial.Items.Count > 0) cboIdMaterial.SelectedIndex = 0; else cboIdMaterial.SelectedIndex = -1;

            txtCantidad.Text = "0";
            txtCostoUnitario.Text = "0.00";
            txtCostoTotal.Text = "0.00";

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
            cboIdEnvio.Focus();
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
            cboIdEnvio.Enabled = enabled;
            cboIdMaterial.Enabled = enabled;
            txtCantidad.Enabled = enabled;
            txtCostoUnitario.Enabled = enabled;

            txtCostoTotal.Enabled = false;
            txtCostoTotal.ReadOnly = true;

            chkEstado.Enabled = enabled;
            txtUsuarioAuditoria.Enabled = enabled;
            dtpFechaAuditoria.Enabled = enabled;
        }

        private void Save()
        {
            try
            {
                var model = GetModelFromForm();

                if (_mode == EditMode.New || model.IdDetalleEnvio == 0)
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
            int.TryParse(txtId.Text, out var id);
            if (id <= 0) return;

            if (MessageBox.Show("¿Eliminar este registro?", "Confirmar",
                                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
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
