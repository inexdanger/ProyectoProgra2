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
    public partial class FrmPagosDistribuidores : KryptonForm
    {
        private enum EditMode { None, New, Edit }
        private EditMode _mode = EditMode.None;

        private readonly PagoDistribuidorDatos _repo = new PagoDistribuidorDatos();
        private readonly DistribuidorDatos _repoDist = new DistribuidorDatos();

        private readonly ErrorProvider _ep = new ErrorProvider();
        private List<Distribuidor> _distribuidores = new List<Distribuidor>();

        public FrmPagosDistribuidores()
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
            if (dtpFechaAuditoria.MinDate < min) dtpFechaAuditoria.MinDate = min;
            if (dtpFechaPago.MinDate < min) dtpFechaPago.MinDate = min;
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

            txtMonto.KeyPress += ValidationHelpers.DecimalOnly_KeyPress;
        }

        private void LoadCombos()
        {
            try
            {
                _distribuidores = _repoDist.Listar("");

                cmbDistribuidor.DisplayMember = "Nombre";
                cmbDistribuidor.ValueMember = "IdDistribuidor";
                cmbDistribuidor.DataSource = _distribuidores;

                cmbMetodoPago.Items.Clear();
                cmbMetodoPago.Items.AddRange(new object[] { "Efectivo", "Transferencia", "Cheque", "Tarjeta" });
                if (cmbMetodoPago.Items.Count > 0)
                    cmbMetodoPago.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar combos: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SetupGridColumns()
        {
            dgv.AutoGenerateColumns = false;
            dgv.Columns.Clear();

            dgv.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "IdPagoDistribuidor",
                HeaderText = "ID",
                Width = 70,
                Name = "IdPagoDistribuidor"
            });

            dgv.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "IdDistribuidor",
                HeaderText = "IdDistrib.",
                Width = 80,
                Name = "IdDistribuidor"
            });

            dgv.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "DistribuidorNombre",
                HeaderText = "Distribuidor",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                Name = "Distribuidor"
            });

            dgv.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "FechaPago",
                HeaderText = "Fecha Pago",
                Width = 110,
                Name = "FechaPago",
                DefaultCellStyle = new DataGridViewCellStyle { Format = "yyyy-MM-dd" }
            });

            dgv.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Monto",
                HeaderText = "Monto",
                Width = 100,
                Name = "Monto",
                DefaultCellStyle = new DataGridViewCellStyle { Format = "N2", Alignment = DataGridViewContentAlignment.MiddleRight }
            });

            dgv.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "MetodoPago",
                HeaderText = "Método",
                Width = 110,
                Name = "MetodoPago"
            });

            dgv.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Referencia",
                HeaderText = "Referencia",
                Width = 140,
                Name = "Referencia"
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
                Width = 90,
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
                var lista = _repo.Listar(filtro);

                var data = from p in lista
                           join d in _distribuidores on p.IdDistribuidor equals d.IdDistribuidor into jd
                           from d in jd.DefaultIfEmpty()
                           select new
                           {
                               p.IdPagoDistribuidor,
                               p.IdDistribuidor,
                               DistribuidorNombre = d != null ? d.Nombre : ("#" + p.IdDistribuidor),
                               p.FechaPago,
                               p.Monto,
                               p.MetodoPago,
                               p.Referencia,
                               p.Estado,
                               p.UsuarioAuditoria,
                               p.FechaAuditoria
                           };

                dgv.DataSource = data.ToList();
                dgv.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar pagos: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private PagoDistribuidor GetSelectedRaw()
        {
            if (dgv.CurrentRow == null) return null;
            try
            {
                var row = dgv.CurrentRow;

                var min = new DateTime(1753, 1, 1);

                var pago = new PagoDistribuidor
                {
                    IdPagoDistribuidor = Convert.ToInt32(row.Cells["IdPagoDistribuidor"].Value),
                    IdDistribuidor = Convert.ToInt32(row.Cells["IdDistribuidor"].Value),
                    FechaPago = row.Cells["FechaPago"].Value == null
                        ? DateTime.Today
                        : Convert.ToDateTime(row.Cells["FechaPago"].Value),
                    Monto = row.Cells["Monto"].Value == null
                        ? 0m
                        : Convert.ToDecimal(row.Cells["Monto"].Value),
                    MetodoPago = row.Cells["MetodoPago"].Value == null
                        ? ""
                        : row.Cells["MetodoPago"].Value.ToString(),
                    Referencia = row.Cells["Referencia"].Value == null
                        ? ""
                        : row.Cells["Referencia"].Value.ToString(),
                    Estado = row.Cells["Estado"].Value != null && Convert.ToBoolean(row.Cells["Estado"].Value),
                    UsuarioAuditoria = row.Cells["UsuarioAuditoria"].Value == null
                        ? ""
                        : row.Cells["UsuarioAuditoria"].Value.ToString(),
                    FechaAuditoria = row.Cells["FechaAuditoria"].Value == null
                        ? DateTime.Now
                        : Convert.ToDateTime(row.Cells["FechaAuditoria"].Value)
                };

                if (pago.FechaPago < min) pago.FechaPago = DateTime.Today;
                if (pago.FechaAuditoria < min) pago.FechaAuditoria = DateTime.Now;

                return pago;
            }
            catch
            {
                return null;
            }
        }

        private void LoadSelectedToEditor()
        {
            var p = GetSelectedRaw();
            if (p == null) return;

            txtId.Text = p.IdPagoDistribuidor.ToString();

            if (_distribuidores.Any(d => d.IdDistribuidor == p.IdDistribuidor))
                cmbDistribuidor.SelectedValue = p.IdDistribuidor;
            else if (cmbDistribuidor.Items.Count > 0)
                cmbDistribuidor.SelectedIndex = 0;

            dtpFechaPago.Value = p.FechaPago;
            txtMonto.Text = p.Monto.ToString("0.00", CultureInfo.InvariantCulture);

            if (!string.IsNullOrWhiteSpace(p.MetodoPago) &&
                cmbMetodoPago.Items.Contains(p.MetodoPago))
                cmbMetodoPago.SelectedItem = p.MetodoPago;
            else if (cmbMetodoPago.Items.Count > 0)
                cmbMetodoPago.SelectedIndex = 0;

            txtReferencia.Text = p.Referencia ?? "";
            chkEstado.Checked = p.Estado;

            txtUsuarioAuditoria.Text = string.IsNullOrWhiteSpace(p.UsuarioAuditoria)
                ? Environment.UserName
                : p.UsuarioAuditoria;

            dtpFechaAuditoria.Value = p.FechaAuditoria;

            SetModeEdit();
        }

        private void ClearEditor()
        {
            _ep.Clear();

            txtId.Text = "0";

            if (cmbDistribuidor.Items.Count > 0)
                cmbDistribuidor.SelectedIndex = 0;

            dtpFechaPago.Value = DateTime.Today;
            txtMonto.Text = "0.00";

            if (cmbMetodoPago.Items.Count > 0)
                cmbMetodoPago.SelectedIndex = 0;

            txtReferencia.Text = "";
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
            cmbDistribuidor.Focus();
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
            cmbDistribuidor.Enabled = enabled;
            dtpFechaPago.Enabled = enabled;
            txtMonto.Enabled = enabled;
            cmbMetodoPago.Enabled = enabled;
            txtReferencia.Enabled = enabled;
            chkEstado.Enabled = enabled;

            txtUsuarioAuditoria.Enabled = false;
            dtpFechaAuditoria.Enabled = false;
        }

        private bool ValidateForm()
        {
            ValidationHelpers.Reset();
            _ep.Clear();

            if (cmbDistribuidor.SelectedItem == null)
            {
                ValidationHelpers.Fails.Add(new ValidationHelpers.Fail
                {
                    Control = cmbDistribuidor,
                    Message = "Selecciona un distribuidor."
                });
            }

            decimal montoParsed;
            bool montoOk = decimal.TryParse(
                (txtMonto.Text ?? "0").Replace(',', '.'),
                NumberStyles.Number,
                CultureInfo.InvariantCulture,
                out montoParsed
            );

            if (!montoOk || montoParsed < 0m)
            {
                _ep.SetError(txtMonto, "Monto inválido.");
            }

            bool okHelpers = ValidationHelpers.Show(_ep, this);
            return okHelpers & montoOk;
        }

        private void Save()
        {
            if (!ValidateForm()) return;

            try
            {
                decimal monto;
                decimal.TryParse(
                    (txtMonto.Text ?? "0").Replace(',', '.'),
                    NumberStyles.Number,
                    CultureInfo.InvariantCulture,
                    out monto
                );

                int idPago;
                int.TryParse(txtId.Text, out idPago);

                int idDistribuidor = 0;
                if (cmbDistribuidor.SelectedValue != null)
                    int.TryParse(cmbDistribuidor.SelectedValue.ToString(), out idDistribuidor);

                var min = new DateTime(1753, 1, 1);
                var fechaPago = dtpFechaPago.Value < min ? DateTime.Today : dtpFechaPago.Value;
                var fechaAud = dtpFechaAuditoria.Value < min ? DateTime.Now : dtpFechaAuditoria.Value;

                var model = new PagoDistribuidor
                {
                    IdPagoDistribuidor = idPago,
                    IdDistribuidor = idDistribuidor,
                    FechaPago = fechaPago.Date,
                    Monto = monto,
                    MetodoPago = cmbMetodoPago.SelectedItem == null ? null : cmbMetodoPago.SelectedItem.ToString(),
                    Referencia = txtReferencia.Text?.Trim(),
                    Estado = chkEstado.Checked,
                    UsuarioAuditoria = Sesion.UsuarioActual?.NombreUsuario ?? Environment.UserName,
                    FechaAuditoria = fechaAud
                };

                if (_mode == EditMode.New || model.IdPagoDistribuidor == 0)
                    _repo.Insertar(model);
                else
                    _repo.Actualizar(model);

                LoadData();
                ClearEditor();
                SetModeNone();
            }
            catch (SqlException ex)
            {
                var msg = ex.Message ?? "";
                if (msg.IndexOf("CHECK", StringComparison.OrdinalIgnoreCase) >= 0 ||
                    msg.IndexOf("constraint", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    MessageBox.Show("Algunos valores no cumplen las reglas de la base de datos.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else if (msg.IndexOf("REFERENCE", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    MessageBox.Show("El distribuidor no existe o está inactivo.", "Relación inválida", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    MessageBox.Show("Error al guardar: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar pago: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Delete()
        {
            int id;
            if (!int.TryParse(txtId.Text, out id) || id <= 0)
            {
                MessageBox.Show("Selecciona un pago.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (MessageBox.Show("¿Eliminar este registro de pago?", "Confirmar",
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
                var msg = ex.Message ?? "";
                if (msg.IndexOf("REFERENCE", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    MessageBox.Show("No se puede eliminar porque está referenciado por otros registros.", "Restricción", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    MessageBox.Show("Error al eliminar: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al eliminar pago: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
