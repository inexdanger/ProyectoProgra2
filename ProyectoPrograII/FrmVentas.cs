using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using Krypton.Toolkit;
using Datos;
using Entidades;
using ProyectoPrograII.Servicios;
using System.IO;

namespace ProyectoPrograII
{
    public partial class FrmVentas : KryptonForm
    {
        private enum EditMode { None, New, Edit }
        private EditMode _mode = EditMode.None;

        private readonly VentaDatos _repo = new VentaDatos();
        private readonly ClienteDatos _repoCli = new ClienteDatos();
        private readonly SucursalDatos _repoSuc = new SucursalDatos();

        private List<Cliente> _clientes = new List<Cliente>();
        private List<Sucursal> _sucursales = new List<Sucursal>();

        private readonly ErrorProvider _ep = new ErrorProvider();

        public FrmVentas()
        {
            InitializeComponent();

            _ep.BlinkStyle = ErrorBlinkStyle.NeverBlink;

            txtTotalVenta.MaxLength = 14;
            txtTotalVenta.KeyPress += ValidationHelpers.DecimalOnly_KeyPress;

            cmbCliente.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSucursal.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMetodoPago.DropDownStyle = ComboBoxStyle.DropDownList;

            txtUsuarioAuditoria.Enabled = false;
            dtpFechaAuditoria.Enabled = false;

            var min = new DateTime(1753, 1, 1);
            if (dtpFechaAuditoria.MinDate < min)
                dtpFechaAuditoria.MinDate = min;

            btnRefrescar.Click += (s, e) =>
            {
                LoadCombos();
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

            LoadCombos();
            SetupGridColumns();
            LoadData();
            SetModeNone();
            ClearEditor();
        }

        private void LoadCombos()
        {
            try
            {
                _clientes = _repoCli.Listar("");
                cmbCliente.DisplayMember = "Nombres";
                cmbCliente.ValueMember = "IdCliente";
                cmbCliente.DataSource = _clientes;

                _sucursales = _repoSuc.Listar("");
                cmbSucursal.DisplayMember = "NombreSucursal";
                cmbSucursal.ValueMember = "IdSucursal";
                cmbSucursal.DataSource = _sucursales;

                cmbMetodoPago.Items.Clear();
                cmbMetodoPago.Items.AddRange(new object[] { "Efectivo", "Transferencia", "Tarjeta", "Cheque" });
                if (cmbMetodoPago.Items.Count > 0)
                    cmbMetodoPago.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al cargar combos: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
        private void SetupGridColumns()
        {
            dgv.AutoGenerateColumns = false;
            dgv.Columns.Clear();

            dgv.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "IdVenta",
                HeaderText = "ID",
                Width = 60,
                Name = "IdVenta"
            });

            dgv.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "IdCliente",
                HeaderText = "IdCli",
                Width = 70,
                Name = "IdCliente"
            });

            dgv.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Cliente",
                HeaderText = "Cliente",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                Name = "Cliente"
            });

            dgv.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "IdSucursal",
                HeaderText = "IdSuc",
                Width = 70,
                Name = "IdSucursal"
            });

            dgv.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Sucursal",
                HeaderText = "Sucursal",
                Width = 160,
                Name = "Sucursal"
            });

            dgv.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "FechaVenta",
                HeaderText = "Fecha",
                Width = 110,
                Name = "FechaVenta",
                DefaultCellStyle = new DataGridViewCellStyle { Format = "yyyy-MM-dd" }
            });

            dgv.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "TotalVenta",
                HeaderText = "Total",
                Width = 100,
                Name = "TotalVenta",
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
                var lista = _repo.Listar(filtro);

                var data = from v in lista
                           join c in _clientes on v.IdCliente equals c.IdCliente into jc
                           from c in jc.DefaultIfEmpty()
                           join s in _sucursales on v.IdSucursal equals s.IdSucursal into js
                           from s in js.DefaultIfEmpty()
                           select new
                           {
                               v.IdVenta,
                               v.IdCliente,
                               Cliente = c != null ? c.Nombres : $"#{v.IdCliente}",
                               v.IdSucursal,
                               Sucursal = s != null ? s.NombreSucursal : $"#{v.IdSucursal}",
                               v.FechaVenta,
                               v.TotalVenta,
                               v.MetodoPago,
                               v.Estado,
                               v.UsuarioAuditoria,
                               v.FechaAuditoria
                           };

                dgv.AutoGenerateColumns = false;
                dgv.DataSource = data.ToList();
                dgv.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al cargar ventas: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private Venta ReadFromGrid()
        {
            if (dgv.CurrentRow == null) return null;
            try
            {
                object Cell(string name) => dgv.CurrentRow.Cells[name]?.Value;

                return new Venta
                {
                    IdVenta = Convert.ToInt32(Cell("IdVenta")),
                    IdCliente = Convert.ToInt32(Cell("IdCliente")),
                    IdSucursal = Convert.ToInt32(Cell("IdSucursal")),
                    FechaVenta = Convert.ToDateTime(Cell("FechaVenta")),
                    TotalVenta = Convert.ToDecimal(Cell("TotalVenta")),
                    MetodoPago = Cell("MetodoPago")?.ToString(),
                    Estado = Convert.ToBoolean(Cell("Estado")),
                    UsuarioAuditoria = Cell("UsuarioAuditoria")?.ToString(),
                    FechaAuditoria = Convert.ToDateTime(Cell("FechaAuditoria"))
                };
            }
            catch
            {
                return null;
            }
        }
        private void LoadSelectedToEditor()
        {
            var v = ReadFromGrid();
            if (v == null) return;

            _ep.Clear();

            txtId.Text = v.IdVenta.ToString();
            cmbCliente.SelectedValue = v.IdCliente;
            cmbSucursal.SelectedValue = v.IdSucursal;

            dtpFechaVenta.Value = v.FechaVenta < new DateTime(1753, 1, 1)
                ? DateTime.Today
                : v.FechaVenta;

            txtTotalVenta.Text = v.TotalVenta.ToString("0.00", CultureInfo.InvariantCulture);

            if (!string.IsNullOrWhiteSpace(v.MetodoPago))
                cmbMetodoPago.SelectedItem = v.MetodoPago;

            chkEstado.Checked = v.Estado;

            txtUsuarioAuditoria.Text = string.IsNullOrWhiteSpace(v.UsuarioAuditoria)
                ? (Sesion.UsuarioActual?.NombreUsuario ?? Environment.UserName)
                : v.UsuarioAuditoria;

            dtpFechaAuditoria.Value = v.FechaAuditoria < new DateTime(1753, 1, 1)
                ? DateTime.Now
                : v.FechaAuditoria;

            SetModeEdit();
        }

        private void ClearEditor()
        {
            _ep.Clear();

            txtId.Text = "0";

            if (cmbCliente.Items.Count > 0) cmbCliente.SelectedIndex = 0;
            if (cmbSucursal.Items.Count > 0) cmbSucursal.SelectedIndex = 0;

            dtpFechaVenta.Value = DateTime.Today;
            txtTotalVenta.Text = "0.00";

            if (cmbMetodoPago.Items.Count > 0) cmbMetodoPago.SelectedIndex = 0;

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
            cmbCliente.Focus();
        }

        private void SetModeEdit()
        {
            _mode = EditMode.Edit;
            btnGuardar.Enabled = true;
            btnCancelar.Enabled = true;
            btnEliminar.Enabled = true;

            ToggleEditor(true);
            cmbCliente.Focus();
        }

        private void ToggleEditor(bool enabled)
        {
            cmbCliente.Enabled = enabled;
            cmbSucursal.Enabled = enabled;
            dtpFechaVenta.Enabled = enabled;
            cmbMetodoPago.Enabled = enabled;
            txtTotalVenta.Enabled = enabled;
            chkEstado.Enabled = enabled;

            txtUsuarioAuditoria.Enabled = false;
            dtpFechaAuditoria.Enabled = false;
        }

        private decimal ParseDecimalFlexible(string raw)
        {
            if (raw == null) return 0m;
            raw = raw.Replace(',', '.');
            decimal.TryParse(
                raw,
                NumberStyles.Number,
                CultureInfo.InvariantCulture,
                out var v);
            return v;
        }

        private bool ValidateForm()
        {
            _ep.Clear();
            var ok = true;

            if (cmbCliente.SelectedItem == null)
            {
                _ep.SetError(cmbCliente, "Selecciona un cliente.");
                ok = false;
            }

            if (cmbSucursal.SelectedItem == null)
            {
                _ep.SetError(cmbSucursal, "Selecciona una sucursal.");
                ok = false;
            }

            var totalParsed = ParseDecimalFlexible(txtTotalVenta.Text);
            if (totalParsed < 0m)
            {
                _ep.SetError(txtTotalVenta, "Total inválido (debe ser ≥ 0).");
                ok = false;
            }

            return ok;
        }
        private void Save()
        {
            if (!ValidateForm()) return;

            try
            {
                var model = new Venta
                {
                    IdVenta = int.TryParse(txtId.Text, out var idParsed) ? idParsed : 0,
                    IdCliente = (int)cmbCliente.SelectedValue,
                    IdSucursal = (int)cmbSucursal.SelectedValue,
                    FechaVenta = dtpFechaVenta.Value.Date,
                    TotalVenta = ParseDecimalFlexible(txtTotalVenta.Text),
                    MetodoPago = cmbMetodoPago.SelectedItem?.ToString(),
                    Estado = chkEstado.Checked,
                    UsuarioAuditoria = Sesion.UsuarioActual?.NombreUsuario ?? Environment.UserName,
                    FechaAuditoria = DateTime.Now
                };

                if (_mode == EditMode.New || model.IdVenta == 0)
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
                        "No se puede guardar por conflicto de referencias (Cliente / Sucursal).",
                        "Restricción",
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
                        "Error al guardar venta: " + ex.Message,
                        "Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al guardar venta: " + ex.Message,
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
                    "Selecciona una venta.",
                    "Atención",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            if (MessageBox.Show(
                "¿Eliminar esta venta?",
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
                        "No se puede eliminar: la venta tiene dependencias (DetalleVentas, Envios, Pagos).",
                        "Restricción",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
                else
                {
                    MessageBox.Show(
                        "Error al eliminar venta: " + ex.Message,
                        "Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al eliminar venta: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
        private void btnComprobanteVenta_Click(object sender, EventArgs e)
        {
            if (dgv.CurrentRow == null)
            {
                MessageBox.Show("Seleccione una venta primero.");
                return;
            }

            int idVenta = Convert.ToInt32(dgv.CurrentRow.Cells["IdVenta"].Value);

            string carpeta = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "ComprobantesFerre502");
            Directory.CreateDirectory(carpeta);

            var service = new ComprobanteService();
            string rutaPdf = service.GenerarComprobanteVenta(idVenta, carpeta);

            MessageBox.Show("Comprobante generado:\n" + rutaPdf, "OK", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
      
}
