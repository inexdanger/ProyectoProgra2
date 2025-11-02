using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using Krypton.Toolkit;
using Datos;
using Entidades;

namespace ProyectoPrograII
{
    public partial class FrmPagosClientes : KryptonForm
    {
        private enum EditMode { None, New, Edit }
        private EditMode _mode = EditMode.None;

        private readonly PagoClienteDatos _repo = new PagoClienteDatos();
        private readonly VentaDatos _repoVenta = new VentaDatos();
        private readonly ErrorProvider _ep = new ErrorProvider();

        private List<Venta> _ventas = new List<Venta>();

        public FrmPagosClientes()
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
                _ventas = _repoVenta.Listar("");

                cmbVenta.DisplayMember = "IdVenta";
                cmbVenta.ValueMember = "IdVenta";
                cmbVenta.DataSource = _ventas;

                cmbMetodoPago.Items.Clear();
                cmbMetodoPago.Items.AddRange(new object[] { "Efectivo", "Transferencia", "Tarjeta", "Cheque" });
                if (cmbMetodoPago.Items.Count > 0) cmbMetodoPago.SelectedIndex = 0;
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
                DataPropertyName = "IdPagoCliente",
                HeaderText = "ID",
                Width = 70,
                Name = "IdPagoCliente"
            });

            dgv.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "IdVenta",
                HeaderText = "IdVenta",
                Width = 80,
                Name = "IdVenta"
            });

            dgv.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "VentaDisplay",
                HeaderText = "Venta",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                Name = "Venta"
            });

            dgv.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "FechaPago",
                HeaderText = "FechaPago",
                Width = 110,
                Name = "FechaPago",
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Format = "yyyy-MM-dd"
                }
            });

            dgv.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Monto",
                HeaderText = "Monto",
                Width = 100,
                Name = "Monto",
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Format = "N2",
                    Alignment = DataGridViewContentAlignment.MiddleRight
                }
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
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Format = "yyyy-MM-dd HH:mm"
                }
            });
        }

        private void LoadData()
        {
            try
            {
                var filtro = txtBuscar?.Text?.Trim() ?? "";
                var lista = _repo.Listar(filtro);

                var data = from p in lista
                           join v in _ventas on p.IdVenta equals v.IdVenta into j
                           from v in j.DefaultIfEmpty()
                           select new
                           {
                               p.IdPagoCliente,
                               p.IdVenta,
                               VentaDisplay = v != null ? ("Venta #" + v.IdVenta) : ("#" + p.IdVenta),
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

        private PagoCliente GetSelected()
        {
            if (dgv.CurrentRow == null) return null;
            try
            {
                var row = dgv.CurrentRow;

                var pago = new PagoCliente
                {
                    IdPagoCliente = Convert.ToInt32(row.Cells["IdPagoCliente"].Value),
                    IdVenta = Convert.ToInt32(row.Cells["IdVenta"].Value),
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

                return pago;
            }
            catch
            {
                return null;
            }
        }

        private void LoadSelectedToEditor()
        {
            var p = GetSelected();
            if (p == null) return;

            txtId.Text = p.IdPagoCliente.ToString();

            if (cmbVenta.Items.Count > 0)
            {
                if (_ventas.Any(v => v.IdVenta == p.IdVenta))
                    cmbVenta.SelectedValue = p.IdVenta;
                else
                    cmbVenta.SelectedIndex = 0;
            }

            var min = new DateTime(1753, 1, 1);
            dtpFechaPago.Value = (p.FechaPago == default || p.FechaPago < min)
                ? DateTime.Today
                : p.FechaPago;

            dtpFechaAuditoria.Value = (p.FechaAuditoria == default || p.FechaAuditoria < min)
                ? DateTime.Now
                : p.FechaAuditoria;

            txtMonto.Text = p.Monto.ToString("0.00", CultureInfo.InvariantCulture);

            if (!string.IsNullOrWhiteSpace(p.MetodoPago) &&
                cmbMetodoPago.Items.Contains(p.MetodoPago))
            {
                cmbMetodoPago.SelectedItem = p.MetodoPago;
            }
            else if (cmbMetodoPago.Items.Count > 0)
            {
                cmbMetodoPago.SelectedIndex = 0;
            }

            txtReferencia.Text = p.Referencia ?? "";
            chkEstado.Checked = p.Estado;

            txtUsuarioAuditoria.Text = string.IsNullOrWhiteSpace(p.UsuarioAuditoria)
                ? Environment.UserName
                : p.UsuarioAuditoria;

            SetModeEdit();
        }

        private void ClearEditor()
        {
            _ep.Clear();

            txtId.Text = "0";

            if (cmbVenta.Items.Count > 0)
                cmbVenta.SelectedIndex = 0;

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
            cmbVenta.Focus();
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
            cmbVenta.Enabled = enabled;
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

            if (cmbVenta.SelectedItem == null)
            {
                ValidationHelpers.Fails.Add(new ValidationHelpers.Fail
                {
                    Control = cmbVenta,
                    Message = "Selecciona una venta."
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

            ValidationHelpers.Require(txtReferencia, "Referencia");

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

                int idVenta = 0;
                if (cmbVenta.SelectedValue != null)
                    int.TryParse(cmbVenta.SelectedValue.ToString(), out idVenta);

                var min = new DateTime(1753, 1, 1);
                var fPago = dtpFechaPago.Value < min ? DateTime.Today : dtpFechaPago.Value;
                var fAud = dtpFechaAuditoria.Value < min ? DateTime.Now : dtpFechaAuditoria.Value;

                var model = new PagoCliente
                {
                    IdPagoCliente = idPago,
                    IdVenta = idVenta,
                    FechaPago = fPago.Date,
                    Monto = monto,
                    MetodoPago = cmbMetodoPago.SelectedItem == null ? null : cmbMetodoPago.SelectedItem.ToString(),
                    Referencia = txtReferencia.Text?.Trim(),
                    Estado = chkEstado.Checked,
                    UsuarioAuditoria = Sesion.UsuarioActual?.NombreUsuario ?? Environment.UserName,
                    FechaAuditoria = fAud
                };

                if (_mode == EditMode.New || model.IdPagoCliente == 0)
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
                    MessageBox.Show("La venta no existe o está inactiva.", "Relación inválida", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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

            if (MessageBox.Show("¿Eliminar este pago?", "Confirmar",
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
