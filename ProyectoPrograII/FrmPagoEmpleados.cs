using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using Krypton.Toolkit;
using Entidades;
using Datos;
using ProyectoPrograII.Servicios;
using System.IO;

namespace ProyectoPrograII
{
    public partial class FrmPagoEmpleados : KryptonForm
    {
        private enum EditMode { None, New, Edit }
        private EditMode _mode = EditMode.None;

        private readonly PagoEmpleadoDatos _repo = new PagoEmpleadoDatos();
        private readonly EmpleadoDatos _repoEmp = new EmpleadoDatos();
        private readonly ErrorProvider _ep = new ErrorProvider();

        private List<Empleado> _empleados = new List<Empleado>();

        public FrmPagoEmpleados()
        {
            InitializeComponent();

            _ep.BlinkStyle = ErrorBlinkStyle.NeverBlink;

            txtHorasExtras.KeyPress += ValidationHelpers.DigitsOnly_KeyPress;
            txtSueldoBase.KeyPress += ValidationHelpers.DecimalOnly_KeyPress;
            txtBonificacion.KeyPress += ValidationHelpers.DecimalOnly_KeyPress;
            txtDescuento.KeyPress += ValidationHelpers.DecimalOnly_KeyPress;

            txtSueldoBase.TextChanged += (s, e) => RecalcTotal();
            txtBonificacion.TextChanged += (s, e) => RecalcTotal();
            txtDescuento.TextChanged += (s, e) => RecalcTotal();
            txtHorasExtras.TextChanged += (s, e) => RecalcTotal();

            txtId.ReadOnly = true;
            txtTotalPago.ReadOnly = true;
            txtUsuarioAuditoria.Enabled = false;
            dtpFechaAuditoria.Enabled = false;

            cmbMetodoPago.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbEmpleado.DropDownStyle = ComboBoxStyle.DropDownList;

            WireEvents();
            LoadCombos();
            SetupGridColumns();
            LoadData();
            SetModeNone();
            ClearEditor();

            var sqlMin = new DateTime(1753, 1, 1);
            if (dtpFechaPago.MinDate < sqlMin) dtpFechaPago.MinDate = sqlMin;
            if (dtpFechaAuditoria.MinDate < sqlMin) dtpFechaAuditoria.MinDate = sqlMin;
        }

        private void WireEvents()
        {
            btnRefrescar.Click += (s, e) => { LoadData(); SetModeNone(); _ep.Clear(); };
            btnNuevo.Click += (s, e) => { ClearEditor(); SetModeNew(); };
            txtBuscar.TextChanged += (s, e) => LoadData();

            dgv.CellClick += (s, e) =>
            {
                if (_mode == EditMode.New) return;
                LoadSelectedToEditor();
            };
            dgv.CellDoubleClick += (s, e) =>
            {
                LoadSelectedToEditor();
                SetModeEdit();
            };

            btnGuardar.Click += (s, e) => Save();
            btnCancelar.Click += (s, e) => { ClearEditor(); SetModeNone(); };
            btnEliminar.Click += (s, e) => Delete();
        }

        private void LoadCombos()
        {
            try
            {
                _empleados = _repoEmp.Listar("");

                cmbEmpleado.DataSource = _empleados.ToList();
                cmbEmpleado.DisplayMember = "Nombres";
                cmbEmpleado.ValueMember = "IdEmpleado";

                cmbMetodoPago.Items.Clear();
                cmbMetodoPago.Items.AddRange(new object[] { "EFECTIVO", "TRANSFERENCIA", "CHEQUE", "DEPOSITO" });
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

            dgv.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "IdPagoEmpleado", HeaderText = "ID", Width = 60, Name = "IdPagoEmpleado" });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "IdEmpleado", HeaderText = "IdEmp", Width = 70, Name = "IdEmpleado" });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Empleado", HeaderText = "Empleado", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill, Name = "Empleado" });

            dgv.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Anio", HeaderText = "Año", Width = 60, Name = "Anio" });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Mes", HeaderText = "Mes", Width = 50, Name = "Mes" });

            dgv.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "SueldoBase",
                HeaderText = "Sueldo",
                Width = 80,
                Name = "SueldoBase",
                DefaultCellStyle = new DataGridViewCellStyle { Format = "N2", Alignment = DataGridViewContentAlignment.MiddleRight }
            });

            dgv.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "HorasExtras",
                HeaderText = "Horas+",
                Width = 70,
                Name = "HorasExtras",
                DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleRight }
            });

            dgv.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Bonificacion",
                HeaderText = "Bonif.",
                Width = 80,
                Name = "Bonificacion",
                DefaultCellStyle = new DataGridViewCellStyle { Format = "N2", Alignment = DataGridViewContentAlignment.MiddleRight }
            });

            dgv.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Descuento",
                HeaderText = "Desc.",
                Width = 80,
                Name = "Descuento",
                DefaultCellStyle = new DataGridViewCellStyle { Format = "N2", Alignment = DataGridViewContentAlignment.MiddleRight }
            });

            dgv.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "TotalPago",
                HeaderText = "Total",
                Width = 90,
                Name = "TotalPago",
                DefaultCellStyle = new DataGridViewCellStyle { Format = "N2", Alignment = DataGridViewContentAlignment.MiddleRight }
            });

            dgv.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "FechaPago",
                HeaderText = "Fecha Pago",
                Width = 110,
                Name = "FechaPago",
                DefaultCellStyle = new DataGridViewCellStyle { Format = "yyyy-MM-dd" }
            });

            dgv.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "MetodoPago", HeaderText = "Método", Width = 90, Name = "MetodoPago" });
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
                var lista = _repo.Listar(filtro);

                var data = from p in lista
                           join emp in _empleados on p.IdEmpleado equals emp.IdEmpleado into je
                           from emp in je.DefaultIfEmpty()
                           select new
                           {
                               p.IdPagoEmpleado,
                               p.IdEmpleado,
                               Empleado = emp != null ? emp.Nombres : ("#" + p.IdEmpleado),
                               p.Anio,
                               p.Mes,
                               p.SueldoBase,
                               p.HorasExtras,
                               p.Bonificacion,
                               p.Descuento,
                               p.TotalPago,
                               p.FechaPago,
                               p.MetodoPago,
                               p.Estado,
                               p.UsuarioAuditoria,
                               p.FechaAuditoria
                           };

                dgv.DataSource = data.ToList();
                dgv.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar pagos de empleados: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private PagoEmpleado GetSelectedRaw()
        {
            if (dgv.CurrentRow == null) return null;
            try
            {
                return new PagoEmpleado
                {
                    IdPagoEmpleado = Convert.ToInt32(dgv.CurrentRow.Cells["IdPagoEmpleado"].Value),
                    IdEmpleado = Convert.ToInt32(dgv.CurrentRow.Cells["IdEmpleado"].Value),
                    Anio = Convert.ToInt32(dgv.CurrentRow.Cells["Anio"].Value),
                    Mes = Convert.ToInt32(dgv.CurrentRow.Cells["Mes"].Value),
                    SueldoBase = Convert.ToDecimal(dgv.CurrentRow.Cells["SueldoBase"].Value),
                    HorasExtras = Convert.ToInt32(dgv.CurrentRow.Cells["HorasExtras"].Value),
                    Bonificacion = Convert.ToDecimal(dgv.CurrentRow.Cells["Bonificacion"].Value),
                    Descuento = Convert.ToDecimal(dgv.CurrentRow.Cells["Descuento"].Value),
                    TotalPago = Convert.ToDecimal(dgv.CurrentRow.Cells["TotalPago"].Value),
                    FechaPago = Convert.ToDateTime(dgv.CurrentRow.Cells["FechaPago"].Value),
                    MetodoPago = dgv.CurrentRow.Cells["MetodoPago"].Value?.ToString(),
                    Estado = Convert.ToBoolean(dgv.CurrentRow.Cells["Estado"].Value),
                    UsuarioAuditoria = dgv.CurrentRow.Cells["UsuarioAuditoria"].Value?.ToString(),
                    FechaAuditoria = Convert.ToDateTime(dgv.CurrentRow.Cells["FechaAuditoria"].Value)
                };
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

            txtId.Text = p.IdPagoEmpleado.ToString();

            if (_empleados.Any(x => x.IdEmpleado == p.IdEmpleado))
                cmbEmpleado.SelectedValue = p.IdEmpleado;
            else if (cmbEmpleado.Items.Count > 0)
                cmbEmpleado.SelectedIndex = 0;

            txtSueldoBase.Text = p.SueldoBase.ToString("0.00", CultureInfo.InvariantCulture);
            txtHorasExtras.Text = p.HorasExtras.ToString();
            txtBonificacion.Text = p.Bonificacion.ToString("0.00", CultureInfo.InvariantCulture);
            txtDescuento.Text = p.Descuento.ToString("0.00", CultureInfo.InvariantCulture);
            txtTotalPago.Text = p.TotalPago.ToString("0.00", CultureInfo.InvariantCulture);

            dtpFechaPago.Value = p.FechaPago;
            chkEstado.Checked = p.Estado;

            txtUsuarioAuditoria.Text = string.IsNullOrWhiteSpace(p.UsuarioAuditoria)
                ? Environment.UserName
                : p.UsuarioAuditoria;
            dtpFechaAuditoria.Value = p.FechaAuditoria;

            var metodo = string.IsNullOrWhiteSpace(p.MetodoPago) ? "EFECTIVO" : p.MetodoPago.ToUpperInvariant();
            var idx = cmbMetodoPago.Items.IndexOf(metodo);
            cmbMetodoPago.SelectedIndex = idx >= 0 ? idx : 0;

            SetModeEdit();
        }

        private decimal ParseDec(string raw)
        {
            if (string.IsNullOrWhiteSpace(raw)) return 0m;
            raw = raw.Replace(',', '.');
            decimal.TryParse(raw, NumberStyles.Number, CultureInfo.InvariantCulture, out var v);
            return v;
        }

        private int ParseInt(string raw)
        {
            if (string.IsNullOrWhiteSpace(raw)) return 0;
            int.TryParse(raw, out var v);
            return v;
        }

        private void RecalcTotal()
        {
            var sueldo = ParseDec(txtSueldoBase.Text);
            var horas = ParseInt(txtHorasExtras.Text);
            var bonif = ParseDec(txtBonificacion.Text);
            var desc = ParseDec(txtDescuento.Text);

            var total = sueldo + bonif - desc;
            if (total < 0) total = 0;

            txtTotalPago.Text = total.ToString("0.00", CultureInfo.InvariantCulture);
        }

        private bool ValidateForm()
        {
            ValidationHelpers.Reset();
            _ep.Clear();

            if (cmbEmpleado.SelectedItem == null)
                ValidationHelpers.Fails.Add(new ValidationHelpers.Fail { Control = cmbEmpleado, Message = "Selecciona un empleado." });

            ValidationHelpers.RequireDecimal(txtSueldoBase, "Sueldo Base", min: 0m);
            ValidationHelpers.RequireDecimal(txtBonificacion, "Bonificación", min: 0m);
            ValidationHelpers.RequireDecimal(txtDescuento, "Descuento", min: 0m);
            ValidationHelpers.RequireInt(txtHorasExtras, "Horas Extras", allowZero: true);

            return ValidationHelpers.Show(_ep, this);
        }

        private PagoEmpleado BuildModelFromForm()
        {
            var sueldo = ParseDec(txtSueldoBase.Text);
            var horas = ParseInt(txtHorasExtras.Text);
            var bonif = ParseDec(txtBonificacion.Text);
            var desc = ParseDec(txtDescuento.Text);
            var total = ParseDec(txtTotalPago.Text);

            var fecha = dtpFechaPago.Value;
            var anio = fecha.Year;
            var mes = fecha.Month;

            return new PagoEmpleado
            {
                IdPagoEmpleado = int.TryParse(txtId.Text, out var id) ? id : 0,
                IdEmpleado = (int)cmbEmpleado.SelectedValue,
                Anio = anio,
                Mes = mes,
                SueldoBase = sueldo,
                HorasExtras = horas,
                Bonificacion = bonif,
                Descuento = desc,
                TotalPago = total,
                FechaPago = fecha,
                MetodoPago = cmbMetodoPago.SelectedItem?.ToString() ?? "EFECTIVO",
                Estado = chkEstado.Checked,
                UsuarioAuditoria = Sesion.UsuarioActual?.NombreUsuario ?? Environment.UserName,
                FechaAuditoria = DateTime.Now
            };
        }

        private void Save()
        {
            if (!ValidateForm()) return;

            try
            {
                var model = BuildModelFromForm();

                if (_mode == EditMode.New || model.IdPagoEmpleado == 0)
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
                    MessageBox.Show("Algunos valores no cumplen las reglas de la base de datos.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else if (msg.IndexOf("REFERENCE", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    MessageBox.Show("El empleado no existe o está inactivo.", "Relación inválida", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
            if (!int.TryParse(txtId.Text, out var id) || id <= 0)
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
                if (ex.Message.IndexOf("REFERENCE", StringComparison.OrdinalIgnoreCase) >= 0)
                    MessageBox.Show("No se puede eliminar porque está referenciado.", "Restricción", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                else
                    MessageBox.Show("No se pudo eliminar: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo eliminar: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearEditor()
        {
            _ep.Clear();

            txtId.Text = "0";
            if (cmbEmpleado.Items.Count > 0) cmbEmpleado.SelectedIndex = 0;
            txtSueldoBase.Text = "0.00";
            txtHorasExtras.Text = "0";
            txtBonificacion.Text = "0.00";
            txtDescuento.Text = "0.00";
            txtTotalPago.Text = "0.00";

            dtpFechaPago.Value = DateTime.Now;
            cmbMetodoPago.SelectedIndex = 0;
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
            cmbEmpleado.Focus();
        }

        private void SetModeEdit()
        {
            _mode = EditMode.Edit;
            btnGuardar.Enabled = true;
            btnCancelar.Enabled = true;
            btnEliminar.Enabled = true;
            ToggleEditor(true);
            cmbEmpleado.Focus();
        }

        private void ToggleEditor(bool enabled)
        {
            cmbEmpleado.Enabled = enabled;
            txtSueldoBase.Enabled = enabled;
            txtHorasExtras.Enabled = enabled;
            txtBonificacion.Enabled = enabled;
            txtDescuento.Enabled = enabled;
            txtTotalPago.Enabled = false;

            dtpFechaPago.Enabled = enabled;
            cmbMetodoPago.Enabled = enabled;
            chkEstado.Enabled = enabled;

            txtUsuarioAuditoria.Enabled = false;
            dtpFechaAuditoria.Enabled = false;
        }
        private void btnReciboPagoEmpleado_Click(object sender, EventArgs e)
        {
            if (dgv.CurrentRow == null)
            {
                MessageBox.Show("Seleccione un pago de empleado primero.");
                return;
            }

            int idPago = Convert.ToInt32(dgv.CurrentRow.Cells["IdPagoEmpleado"].Value);

            string carpeta = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "ComprobantesFerre502");
            Directory.CreateDirectory(carpeta);

            var service = new ComprobanteService();
            string rutaPdf = service.GenerarComprobantePagoEmpleado(idPago, carpeta);

            MessageBox.Show("Recibo de nómina generado:\n" + rutaPdf, "OK", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
