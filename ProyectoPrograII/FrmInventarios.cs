using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Windows.Forms;
using Krypton.Toolkit;
using Datos;
using Entidades;

namespace ProyectoPrograII
{
    public partial class FrmInventarios : KryptonForm
    {
        private enum EditMode { None, New, Edit }
        private EditMode _mode = EditMode.None;

        private readonly InventarioDatos _repo = new InventarioDatos();
        private readonly SucursalDatos _repoSuc = new SucursalDatos();
        private readonly MaterialDatos _repoMat = new MaterialDatos();

        private readonly ErrorProvider _ep = new ErrorProvider();

        private List<Sucursal> _sucursales = new List<Sucursal>();
        private List<Material> _materiales = new List<Material>();

        public FrmInventarios()
        {
            InitializeComponent();

            _ep.BlinkStyle = ErrorBlinkStyle.NeverBlink;

            WireEvents();
            LoadCombos();
            SetupGridColumns();
            LoadData();
            SetModeNone();
            ClearEditor();

            var min = new DateTime(1753, 1, 1);
            if (dtpFechaUltAct.MinDate < min) dtpFechaUltAct.MinDate = min;
            if (dtpFechaAuditoria.MinDate < min) dtpFechaAuditoria.MinDate = min;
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

            txtCantidad.KeyPress += ValidationHelpers.DigitsOnly_KeyPress;
            txtStockMinimo.KeyPress += ValidationHelpers.DigitsOnly_KeyPress;
        }

        private void LoadCombos()
        {
            try
            {
                _sucursales = _repoSuc.Listar("");
                cmbSucursal.DisplayMember = "NombreSucursal";
                cmbSucursal.ValueMember = "IdSucursal";
                cmbSucursal.DataSource = _sucursales;

                _materiales = _repoMat.Listar("");
                cmbMaterial.DisplayMember = "Nombre"; 
                cmbMaterial.ValueMember = "IdMaterial";
                cmbMaterial.DataSource = _materiales;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar combos: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SetupGridColumns()
        {
            dgv.AutoGenerateColumns = false;

            if (dgv.Columns["FechaUltimaActualizacion"] is DataGridViewTextBoxColumn cFua)
                cFua.DefaultCellStyle.Format = "yyyy-MM-dd";

            if (dgv.Columns["FechaAuditoria"] is DataGridViewTextBoxColumn cFa)
                cFa.DefaultCellStyle.Format = "yyyy-MM-dd HH:mm";

            if (dgv.Columns["Sucursal"] != null)
                dgv.Columns["Sucursal"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        }

        private void LoadData()
        {
            try
            {
                var filtro = txtBuscar?.Text?.Trim() ?? "";
                var lista = _repo.Listar(filtro);

                var data = from i in lista
                           join s in _sucursales on i.IdSucursal equals s.IdSucursal into js
                           from s in js.DefaultIfEmpty()
                           join m in _materiales on i.IdMaterial equals m.IdMaterial into jm
                           from m in jm.DefaultIfEmpty()
                           select new
                           {
                               i.IdInventario,
                               i.IdSucursal,
                               Sucursal = s != null ? s.NombreSucursal : ("#" + i.IdSucursal),
                               i.IdMaterial,
                               Material = m != null ? m.Nombre : ("#" + i.IdMaterial),
                               i.Cantidad,
                               i.StockMinimo,
                               i.FechaUltimaActualizacion,
                               i.Estado,
                               i.UsuarioAuditoria,
                               i.FechaAuditoria
                           };

                dgv.DataSource = data.ToList();
                dgv.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar inventarios: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private Inventario GetSelected()
        {
            if (dgv.CurrentRow == null) return null;
            try
            {
                var row = dgv.CurrentRow;
                var inv = new Inventario
                {
                    IdInventario = Convert.ToInt32(row.Cells["IdInventario"].Value),
                    IdSucursal = Convert.ToInt32(row.Cells["IdSucursal"].Value),
                    IdMaterial = Convert.ToInt32(row.Cells["IdMaterial"].Value),
                    Cantidad = Convert.ToInt32(row.Cells["Cantidad"].Value),
                    StockMinimo = Convert.ToInt32(row.Cells["StockMinimo"].Value),
                    FechaUltimaActualizacion = Convert.ToDateTime(row.Cells["FechaUltimaActualizacion"].Value),
                    Estado = Convert.ToBoolean(row.Cells["Estado"].Value),
                    UsuarioAuditoria = row.Cells["UsuarioAuditoria"].Value == null
                        ? ""
                        : row.Cells["UsuarioAuditoria"].Value.ToString(),
                    FechaAuditoria = Convert.ToDateTime(row.Cells["FechaAuditoria"].Value)
                };
                return inv;
            }
            catch
            {
                return null;
            }
        }

        private void LoadSelectedToEditor()
        {
            var i = GetSelected();
            if (i == null) return;

            txtId.Text = i.IdInventario.ToString();

            if (_sucursales.Any(s => s.IdSucursal == i.IdSucursal))
                cmbSucursal.SelectedValue = i.IdSucursal;
            else if (cmbSucursal.Items.Count > 0)
                cmbSucursal.SelectedIndex = 0;

            if (_materiales.Any(m => m.IdMaterial == i.IdMaterial))
                cmbMaterial.SelectedValue = i.IdMaterial;
            else if (cmbMaterial.Items.Count > 0)
                cmbMaterial.SelectedIndex = 0;

            txtCantidad.Text = i.Cantidad.ToString();
            txtStockMinimo.Text = i.StockMinimo.ToString();

            var min = new DateTime(1753, 1, 1);
            dtpFechaUltAct.Value = (i.FechaUltimaActualizacion == default || i.FechaUltimaActualizacion < min)
                ? DateTime.Today
                : i.FechaUltimaActualizacion;

            chkEstado.Checked = i.Estado;

            txtUsuarioAuditoria.Text = string.IsNullOrWhiteSpace(i.UsuarioAuditoria)
                ? Environment.UserName
                : i.UsuarioAuditoria;

            dtpFechaAuditoria.Value = (i.FechaAuditoria == default || i.FechaAuditoria < min)
                ? DateTime.Now
                : i.FechaAuditoria;

            SetModeEdit();
        }

        private void ClearEditor()
        {
            _ep.Clear();

            txtId.Text = "0";
            if (cmbSucursal.Items.Count > 0) cmbSucursal.SelectedIndex = 0;
            if (cmbMaterial.Items.Count > 0) cmbMaterial.SelectedIndex = 0;

            txtCantidad.Text = "0";
            txtStockMinimo.Text = "0";

            dtpFechaUltAct.Value = DateTime.Today;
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
            cmbSucursal.Focus();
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
            cmbSucursal.Enabled = enabled;
            cmbMaterial.Enabled = enabled;
            txtCantidad.Enabled = enabled;
            txtStockMinimo.Enabled = enabled;
            dtpFechaUltAct.Enabled = enabled;
            chkEstado.Enabled = enabled;

            txtUsuarioAuditoria.Enabled = false;
            dtpFechaAuditoria.Enabled = false;
        }

        private bool ValidateForm()
        {
            ValidationHelpers.Reset();
            _ep.Clear();

            if (cmbSucursal.SelectedItem == null)
                ValidationHelpers.Fails.Add(new ValidationHelpers.Fail
                {
                    Control = cmbSucursal,
                    Message = "Selecciona una sucursal."
                });

            if (cmbMaterial.SelectedItem == null)
                ValidationHelpers.Fails.Add(new ValidationHelpers.Fail
                {
                    Control = cmbMaterial,
                    Message = "Selecciona un material."
                });

            ValidationHelpers.RequireInt(txtCantidad, "Cantidad", allowZero: true);
            ValidationHelpers.RequireInt(txtStockMinimo, "Stock mínimo", allowZero: true);

            return ValidationHelpers.Show(_ep, this);
        }

        private void Save()
        {
            if (!ValidateForm()) return;

            try
            {
                int.TryParse(txtId.Text, out var id);
                int.TryParse(txtCantidad.Text, out var cant);
                int.TryParse(txtStockMinimo.Text, out var stockMin);

                var min = new DateTime(1753, 1, 1);
                var fechaUlt = dtpFechaUltAct.Value < min ? DateTime.Today : dtpFechaUltAct.Value;
                var fechaAud = dtpFechaAuditoria.Value < min ? DateTime.Now : dtpFechaAuditoria.Value;

                var model = new Inventario
                {
                    IdInventario = id,
                    IdSucursal = (int)cmbSucursal.SelectedValue,
                    IdMaterial = (int)cmbMaterial.SelectedValue,
                    Cantidad = cant,
                    StockMinimo = stockMin,
                    FechaUltimaActualizacion = fechaUlt,
                    Estado = chkEstado.Checked,
                    UsuarioAuditoria = Sesion.UsuarioActual?.NombreUsuario ?? Environment.UserName,
                    FechaAuditoria = fechaAud
                };

                if (_mode == EditMode.New || model.IdInventario == 0)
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
                if (msg.IndexOf("CHECK", StringComparison.OrdinalIgnoreCase) >= 0 ||
                    msg.IndexOf("constraint", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    MessageBox.Show(
                        "Algunos valores no cumplen las reglas de la base de datos.",
                        "Validación",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                }
                else if (msg.IndexOf("REFERENCE", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    MessageBox.Show(
                        "La sucursal o el material no existen o están inactivos.",
                        "Relación inválida",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                }
                else
                {
                    MessageBox.Show(
                        "Error al guardar: " + ex.Message,
                        "Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al guardar inventario: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void Delete()
        {
            if (!int.TryParse(txtId.Text, out var id) || id <= 0)
            {
                MessageBox.Show("Selecciona un registro de inventario.", "Atención",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (MessageBox.Show("¿Eliminar este registro de inventario?", "Confirmar",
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
                if (ex.Message.IndexOf("REFERENCE", StringComparison.OrdinalIgnoreCase) >= 0)
                    MessageBox.Show(
                        "No se puede eliminar porque está referenciado por otros registros.",
                        "Restricción",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                else
                    MessageBox.Show(
                        "Error al eliminar inventario: " + ex.Message,
                        "Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al eliminar inventario: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
    }
}
