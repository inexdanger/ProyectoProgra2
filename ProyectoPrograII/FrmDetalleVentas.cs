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
    public partial class FrmDetalleVentas : KryptonForm
    {
        private enum EditMode { None, New, Edit }
        private EditMode _mode = EditMode.None;

        private readonly DetalleVentaDatos _repo = new DetalleVentaDatos();
        private readonly VentaDatos _repoVenta = new VentaDatos();
        private readonly MaterialDatos _repoMat = new MaterialDatos();

        private List<Venta> _ventas = new List<Venta>();
        private List<Material> _materiales = new List<Material>();
        private readonly ErrorProvider _ep = new ErrorProvider();

        public FrmDetalleVentas()
        {
            InitializeComponent();

            _ep.BlinkStyle = ErrorBlinkStyle.NeverBlink;

            LoadCombos();
            LoadData();
            SetModeNone();
            WireEvents();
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

            txtCantidad.TextChanged += (s, e) => Recalculate();
            txtPrecioUnitario.TextChanged += (s, e) => Recalculate();
            cmbDescuento.SelectedIndexChanged += (s, e) => Recalculate();

            txtCantidad.KeyPress += ValidationHelpers.DigitsOnly_KeyPress;
            txtPrecioUnitario.KeyPress += ValidationHelpers.DecimalOnly_KeyPress;
        }

        private void LoadCombos()
        {
            try
            {
                _ventas = _repoVenta.Listar("");
                cmbVenta.DisplayMember = "IdVenta";
                cmbVenta.ValueMember = "IdVenta";
                cmbVenta.DataSource = _ventas;

                _materiales = _repoMat.Listar("");
                cmbMaterial.DisplayMember = "Nombre";
                cmbMaterial.ValueMember = "IdMaterial";
                cmbMaterial.DataSource = _materiales;

                cmbDescuento.Items.Clear();
                cmbDescuento.Items.AddRange(new object[] { "0", "5", "10", "15" });
                cmbDescuento.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar combos: " + ex.Message,
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadData()
        {
            try
            {
                var filtro = txtBuscar?.Text?.Trim() ?? "";
                var lista = _repo.Listar(filtro);

                var data = from d in lista
                           join v in _ventas on d.IdVenta equals v.IdVenta into jv
                           from v in jv.DefaultIfEmpty()
                           join m in _materiales on d.IdMaterial equals m.IdMaterial into jm
                           from m in jm.DefaultIfEmpty()
                           select new
                           {
                               d.IdDetalleVenta,
                               d.IdVenta,
                               Venta = v != null ? v.IdVenta.ToString() : ("#" + d.IdVenta),
                               d.IdMaterial,
                               Material = m != null ? m.Nombre : ("#" + d.IdMaterial),
                               d.Cantidad,
                               d.PrecioUnitario,
                               d.Descuento,
                               d.Impuesto,
                               d.Total,
                               d.Estado,
                               d.UsuarioAuditoria,
                               d.FechaAuditoria
                           };

                dgv.DataSource = data.ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar detalle de ventas: " + ex.Message,
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private DetalleVenta ReadFromGrid()
        {
            if (dgv.CurrentRow == null) return null;
            try
            {
                return new DetalleVenta
                {
                    IdDetalleVenta = Convert.ToInt32(dgv.CurrentRow.Cells["IdDetalleVenta"].Value),
                    IdVenta = Convert.ToInt32(dgv.CurrentRow.Cells["IdVenta"].Value),
                    IdMaterial = Convert.ToInt32(dgv.CurrentRow.Cells["IdMaterial"].Value),
                    Cantidad = Convert.ToInt32(dgv.CurrentRow.Cells["Cantidad"].Value),
                    PrecioUnitario = Convert.ToDecimal(dgv.CurrentRow.Cells["PrecioUnitario"].Value),
                    Descuento = Convert.ToDecimal(dgv.CurrentRow.Cells["Descuento"].Value),
                    Impuesto = Convert.ToDecimal(dgv.CurrentRow.Cells["Impuesto"].Value),
                    Total = Convert.ToDecimal(dgv.CurrentRow.Cells["Total"].Value),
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
            var d = ReadFromGrid();
            if (d == null) return;

            txtId.Text = d.IdDetalleVenta.ToString();
            cmbVenta.SelectedValue = d.IdVenta;
            cmbMaterial.SelectedValue = d.IdMaterial;
            txtCantidad.Text = d.Cantidad.ToString();
            txtPrecioUnitario.Text = d.PrecioUnitario.ToString("0.00");

            decimal subtotal = d.PrecioUnitario * d.Cantidad;
            int pct = subtotal > 0
                ? (int)Math.Round(d.Descuento / subtotal * 100m)
                : 0;

            cmbDescuento.SelectedItem =
                (pct == 5 || pct == 10 || pct == 15) ? pct.ToString() : "0";

            txtDescuento.Text = d.Descuento.ToString("0.00");
            txtImpuesto.Text = d.Impuesto.ToString("0.00");
            txtTotal.Text = d.Total.ToString("0.00");

            chkEstado.Checked = d.Estado;
            txtUsuarioAuditoria.Text = d.UsuarioAuditoria ?? (Sesion.UsuarioActual?.NombreUsuario ?? Environment.UserName);
            dtpFechaAuditoria.Value = d.FechaAuditoria == default ? DateTime.Now : d.FechaAuditoria;

            SetModeEdit();
        }

        private void ClearEditor()
        {
            _ep.Clear();

            txtId.Text = "0";
            if (cmbVenta.Items.Count > 0) cmbVenta.SelectedIndex = 0;
            if (cmbMaterial.Items.Count > 0) cmbMaterial.SelectedIndex = 0;

            txtCantidad.Text = "1";
            txtPrecioUnitario.Text = "0.00";
            cmbDescuento.SelectedItem = "0";
            txtDescuento.Text = "0.00";
            txtImpuesto.Text = "0.00";
            txtTotal.Text = "0.00";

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
        }

        private void SetModeNew()
        {
            _mode = EditMode.New;
            btnGuardar.Enabled = true;
            btnCancelar.Enabled = true;
            btnEliminar.Enabled = false;
            cmbVenta.Focus();
        }

        private void SetModeEdit()
        {
            _mode = EditMode.Edit;
            btnGuardar.Enabled = true;
            btnCancelar.Enabled = true;
            btnEliminar.Enabled = true;
        }

        private bool ValidateForm()
        {
            ValidationHelpers.Reset();

            ValidationHelpers.RequireCombo(cmbVenta, "Venta");
            ValidationHelpers.RequireCombo(cmbMaterial, "Material");
            ValidationHelpers.RequireInt(txtCantidad, "Cantidad", min: 1);
            ValidationHelpers.RequireDecimal(txtPrecioUnitario, "Precio unitario", min: 0);

            return ValidationHelpers.Show(_ep, this);
        }

        private void Recalculate()
        {
            if (!int.TryParse(txtCantidad.Text, out var cant) || cant <= 0)
                cant = 0;

            if (!decimal.TryParse(txtPrecioUnitario.Text, out var precio) || precio < 0)
                precio = 0m;

            decimal subtotal = precio * cant;

            int pct = 0;
            if (cmbDescuento.SelectedItem != null)
                int.TryParse(cmbDescuento.SelectedItem.ToString(), out pct);

            decimal descuento = Math.Round(subtotal * pct / 100m, 2);
            decimal baseImp = subtotal - descuento;
            decimal impuesto = Math.Round(baseImp * 0.12m, 2);
            decimal total = Math.Round(baseImp + impuesto, 2);

            txtDescuento.Text = descuento.ToString("0.00");
            txtImpuesto.Text = impuesto.ToString("0.00");
            txtTotal.Text = total.ToString("0.00");
        }

        private void Save()
        {
            if (!ValidateForm()) return;
            Recalculate();

            try
            {
                var model = new DetalleVenta
                {
                    IdDetalleVenta = int.TryParse(txtId.Text, out var id) ? id : 0,
                    IdVenta = (int)cmbVenta.SelectedValue,
                    IdMaterial = (int)cmbMaterial.SelectedValue,
                    Cantidad = int.Parse(txtCantidad.Text),
                    PrecioUnitario = decimal.Parse(txtPrecioUnitario.Text),
                    Descuento = decimal.Parse(txtDescuento.Text),
                    Impuesto = decimal.Parse(txtImpuesto.Text),
                    Total = decimal.Parse(txtTotal.Text),
                    Estado = chkEstado.Checked,
                    UsuarioAuditoria = Sesion.UsuarioActual?.NombreUsuario ?? Environment.UserName,
                    FechaAuditoria = DateTime.Now
                };

                if (_mode == EditMode.New || model.IdDetalleVenta == 0)
                    _repo.Insertar(model);
                else
                    _repo.Actualizar(model);

                _repoVenta.RecalcularYActualizarTotal(model.IdVenta, model.UsuarioAuditoria);

                LoadData();
                ClearEditor();
                SetModeNone();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Error SQL al guardar: " + ex.Message,
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar detalle: " + ex.Message,
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Delete()
        {
            if (!int.TryParse(txtId.Text, out var id) || id <= 0)
            {
                MessageBox.Show("Selecciona un registro.", "Atención",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int idVenta = 0;
            if (cmbVenta.SelectedValue != null)
                idVenta = (int)cmbVenta.SelectedValue;

            if (MessageBox.Show("¿Eliminar este detalle?", "Confirmar",
                                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                _repo.Eliminar(id);

                if (idVenta > 0)
                    _repoVenta.RecalcularYActualizarTotal(idVenta, Environment.UserName);

                LoadData();
                ClearEditor();
                SetModeNone();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Error SQL al eliminar: " + ex.Message,
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al eliminar detalle: " + ex.Message,
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
