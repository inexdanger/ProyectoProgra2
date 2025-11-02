using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using Krypton.Toolkit;
using Entidades;
using Datos;

namespace ProyectoPrograII
{
    public partial class FrmMateriales : KryptonForm
    {
        private enum EditMode { None, New, Edit }
        private EditMode _mode = EditMode.None;

        private readonly MaterialDatos _repo = new MaterialDatos();
        private readonly DistribuidorDatos _repoDist = new DistribuidorDatos();

        private readonly ErrorProvider _ep = new ErrorProvider();

        private List<Distribuidor> _distribuidores = new List<Distribuidor>();

        public FrmMateriales()
        {
            InitializeComponent();

            _ep.BlinkStyle = ErrorBlinkStyle.NeverBlink;

            WireEvents();
            LoadDistribuidores();
            SetupGridColumns();
            LoadData();
            SetModeNone();
            ClearEditor();

            var min = new DateTime(1753, 1, 1);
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

            txtPrecio.KeyPress += ValidationHelpers.DecimalOnly_KeyPress;
            txtStock.KeyPress += ValidationHelpers.DigitsOnly_KeyPress;
        }

        private void LoadDistribuidores()
        {
            try
            {
                _distribuidores = _repoDist.Listar("") ?? new List<Distribuidor>();

                var activos = _distribuidores
                    .Where(d => d.Estado)
                    .OrderBy(d => d.Nombre)
                    .ToList();

                cboDistribuidor.DisplayMember = "Nombre";
                cboDistribuidor.ValueMember = "IdDistribuidor";
                cboDistribuidor.DataSource = activos;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar distribuidores: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SetupGridColumns()
        {
            dgv.AutoGenerateColumns = false;
            dgv.Columns.Clear();

            dgv.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "IdMaterial", HeaderText = "ID", Width = 70, Name = "IdMaterial" });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "IdDistribuidor", HeaderText = "IdDist", Width = 70, Name = "IdDistribuidor" });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "DistribuidorNombre", HeaderText = "Distribuidor", Width = 150, Name = "DistribuidorNombre" });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "CodigoBarra", HeaderText = "Código Barra", Width = 120, Name = "CodigoBarra" });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Nombre", HeaderText = "Nombre", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill, Name = "Nombre" });
            dgv.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Precio",
                HeaderText = "Precio",
                Width = 90,
                Name = "Precio",
                DefaultCellStyle = new DataGridViewCellStyle { Format = "N2", Alignment = DataGridViewContentAlignment.MiddleRight }
            });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Stock", HeaderText = "Stock", Width = 70, Name = "Stock" });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Categoria", HeaderText = "Categoría", Width = 110, Name = "Categoria" });
            dgv.Columns.Add(new DataGridViewCheckBoxColumn { DataPropertyName = "Estado", HeaderText = "Activo", Width = 60, Name = "Estado" });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "UsuarioAuditoria", HeaderText = "UsrAud", Width = 90, Name = "UsuarioAuditoria" });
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
                string filtro = txtBuscar != null ? txtBuscar.Text.Trim() : "";
                var lista = _repo.Listar(filtro);

                var data = from m in lista
                           join d in _distribuidores on m.IdDistribuidor equals d.IdDistribuidor into jd
                           from d in jd.DefaultIfEmpty()
                           select new
                           {
                               m.IdMaterial,
                               m.IdDistribuidor,
                               DistribuidorNombre = d != null ? d.Nombre : ("#" + m.IdDistribuidor.ToString()),
                               m.CodigoBarra,
                               m.Nombre,
                               m.Precio,
                               m.Stock,
                               m.Categoria,
                               m.Estado,
                               m.UsuarioAuditoria,
                               m.FechaAuditoria
                           };

                dgv.DataSource = data.ToList();
                dgv.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar materiales: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private Material GetSelected()
        {
            if (dgv.CurrentRow == null) return null;

            try
            {
                var row = dgv.CurrentRow;

                var m = new Material();

                object v;

                v = row.Cells["IdMaterial"].Value;
                m.IdMaterial = v == null ? 0 : Convert.ToInt32(v);

                v = row.Cells["IdDistribuidor"].Value;
                m.IdDistribuidor = v == null ? 0 : Convert.ToInt32(v);

                v = row.Cells["CodigoBarra"].Value;
                m.CodigoBarra = v == null ? "" : v.ToString();

                v = row.Cells["Nombre"].Value;
                m.Nombre = v == null ? "" : v.ToString();

                v = row.Cells["Precio"].Value;
                m.Precio = v == null ? 0m : Convert.ToDecimal(v);

                v = row.Cells["Stock"].Value;
                m.Stock = v == null ? 0 : Convert.ToInt32(v);

                v = row.Cells["Categoria"].Value;
                m.Categoria = v == null ? "" : v.ToString();

                v = row.Cells["Estado"].Value;
                m.Estado = v != null && Convert.ToBoolean(v);

                v = row.Cells["UsuarioAuditoria"].Value;
                m.UsuarioAuditoria = v == null ? "" : v.ToString();

                v = row.Cells["FechaAuditoria"].Value;
                m.FechaAuditoria = v == null ? DateTime.Now : Convert.ToDateTime(v);

                return m;
            }
            catch
            {
                return null;
            }
        }

        private void LoadSelectedToEditor()
        {
            var m = GetSelected();
            if (m == null) return;

            txtId.Text = m.IdMaterial.ToString();

            if (cboDistribuidor.Items.Count > 0)
            {
                if (_distribuidores.Any(d => d.IdDistribuidor == m.IdDistribuidor))
                {
                    cboDistribuidor.SelectedValue = m.IdDistribuidor;
                }
                else
                {
                    cboDistribuidor.SelectedIndex = 0;
                }
            }

            txtCodigoBarra.Text = m.CodigoBarra;
            txtNombre.Text = m.Nombre;
            txtPrecio.Text = m.Precio.ToString("0.00", CultureInfo.InvariantCulture);
            txtStock.Text = m.Stock.ToString();
            txtCategoria.Text = m.Categoria;
            chkEstado.Checked = m.Estado;

            txtUsuarioAuditoria.Text = string.IsNullOrWhiteSpace(m.UsuarioAuditoria)
                ? Environment.UserName
                : m.UsuarioAuditoria;

            var min = new DateTime(1753, 1, 1);
            dtpFechaAuditoria.Value = (m.FechaAuditoria == default(DateTime) || m.FechaAuditoria < min)
                ? DateTime.Now
                : m.FechaAuditoria;

            SetModeEdit();
        }

        private Material GetModelFromForm()
        {
            int id;
            int.TryParse(txtId.Text, out id);

            int idDist = 0;
            if (cboDistribuidor.SelectedValue != null)
            {
                int.TryParse(cboDistribuidor.SelectedValue.ToString(), out idDist);
            }

            decimal precio;
            decimal.TryParse(
                (txtPrecio.Text ?? "0").Replace(',', '.'),
                NumberStyles.Number,
                CultureInfo.InvariantCulture,
                out precio);

            int stock;
            int.TryParse(txtStock.Text, out stock);

            var min = new DateTime(1753, 1, 1);
            var fechaAud = dtpFechaAuditoria.Value < min ? DateTime.Now : dtpFechaAuditoria.Value;

            var m = new Material
            {
                IdMaterial = id,
                IdDistribuidor = idDist,
                CodigoBarra = txtCodigoBarra.Text != null ? txtCodigoBarra.Text.Trim() : null,
                Nombre = txtNombre.Text != null ? txtNombre.Text.Trim() : null,
                Precio = precio,
                Stock = stock,
                Categoria = txtCategoria.Text != null ? txtCategoria.Text.Trim() : null,
                Estado = chkEstado.Checked,
                UsuarioAuditoria = Sesion.UsuarioActual != null && !string.IsNullOrWhiteSpace(Sesion.UsuarioActual.NombreUsuario)
                    ? Sesion.UsuarioActual.NombreUsuario
                    : Environment.UserName,
                FechaAuditoria = fechaAud
            };

            return m;
        }

        private void ClearEditor()
        {
            _ep.Clear();

            txtId.Text = "0";

            if (cboDistribuidor.Items.Count > 0)
                cboDistribuidor.SelectedIndex = 0;

            txtCodigoBarra.Text = "";
            txtNombre.Text = "";
            txtPrecio.Text = "0.00";
            txtStock.Text = "0";
            txtCategoria.Text = "";
            chkEstado.Checked = true;

            txtUsuarioAuditoria.Text = Sesion.UsuarioActual != null && !string.IsNullOrWhiteSpace(Sesion.UsuarioActual.NombreUsuario)
                ? Sesion.UsuarioActual.NombreUsuario
                : Environment.UserName;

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

            if (cboDistribuidor.Items.Count > 0)
                cboDistribuidor.Focus();
            else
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
            cboDistribuidor.Enabled = enabled;
            txtCodigoBarra.Enabled = enabled;
            txtNombre.Enabled = enabled;
            txtPrecio.Enabled = enabled;
            txtStock.Enabled = enabled;
            txtCategoria.Enabled = enabled;
            chkEstado.Enabled = enabled;

            txtUsuarioAuditoria.Enabled = false;
            dtpFechaAuditoria.Enabled = false;
        }

        private bool ValidateForm()
        {
            ValidationHelpers.Reset();
            _ep.Clear();

            if (cboDistribuidor.SelectedItem == null)
            {
                ValidationHelpers.Fails.Add(new ValidationHelpers.Fail
                {
                    Control = cboDistribuidor,
                    Message = "Selecciona un distribuidor."
                });
            }

            ValidationHelpers.Require(txtNombre, "Nombre");

            decimal precioParsed;
            bool precioOk = decimal.TryParse(
                (txtPrecio.Text ?? "0").Replace(',', '.'),
                NumberStyles.Number,
                CultureInfo.InvariantCulture,
                out precioParsed);

            if (!precioOk || precioParsed < 0m)
            {
                _ep.SetError(txtPrecio, "Precio inválido.");
            }

            ValidationHelpers.RequireInt(txtStock, "Stock", allowZero: true);

            bool okBasico = ValidationHelpers.Show(_ep, this);
            return okBasico & precioOk;
        }

        private void Save()
        {
            if (!ValidateForm()) return;

            try
            {
                var model = GetModelFromForm();

                if (_mode == EditMode.New || model.IdMaterial == 0)
                    _repo.Insertar(model);
                else
                    _repo.Actualizar(model);

                LoadData();
                ClearEditor();
                SetModeNone();
            }
            catch (SqlException ex)
            {
                string msg = ex.Message;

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
                        "El distribuidor no existe o está inactivo.",
                        "Relación inválida",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                }
                else if (msg.IndexOf("UQ_Materiales_CodigoBarra", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    MessageBox.Show(
                        "El código de barra ya está registrado.",
                        "Duplicado",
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
                    "Error al guardar: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void Delete()
        {
            int id;
            if (!int.TryParse(txtId.Text, out id) || id <= 0)
            {
                MessageBox.Show(
                    "Selecciona un material de la lista.",
                    "Información",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
                return;
            }

            if (MessageBox.Show(
                "¿Eliminar este material?",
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
            catch (SqlException ex)
            {
                if (ex.Message.IndexOf("REFERENCE", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    MessageBox.Show(
                        "No se puede eliminar porque está referenciado por inventarios o ventas.",
                        "Restricción",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                }
                else
                {
                    MessageBox.Show(
                        "No se pudo eliminar: " + ex.Message,
                        "Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "No se pudo eliminar: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
    }
}
