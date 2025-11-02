using System;
using System.Linq;
using System.Windows.Forms;
using Krypton.Toolkit;
using Datos;
using Entidades;
using System.Collections.Generic;
using System.Diagnostics;

namespace ProyectoPrograII
{
    public partial class FrmDashInventario : KryptonForm
    {
        private readonly DashInventarioDatos _repo = new DashInventarioDatos();

        public FrmDashInventario()
        {
            InitializeComponent();
            CargarSucursales();
            CargarEstadosInv();
            InicializarFiltros();
            CargarDashboard();
        }

        private void InicializarFiltros()
        {
            chkSoloCritico.Checked = true;
        }

        private void CargarSucursales()
        {
            var sucs = _repo.ListarSucursalesActivas();

            var lista = new List<SucursalLite>();
            lista.Add(new SucursalLite
            {
                IdSucursal = 0,
                NombreSucursal = "-- Todas --"
            });
            lista.AddRange(sucs);

            cboSucursalInv.DataSource = lista;
            cboSucursalInv.DisplayMember = "NombreSucursal";
            cboSucursalInv.ValueMember = "IdSucursal";
            cboSucursalInv.SelectedIndex = 0;
        }

        private void CargarEstadosInv()
        {
            var estados = _repo.ListarEstadosInventario();
            cboEstadoInv.DataSource = estados;
            cboEstadoInv.DisplayMember = "Descripcion";
            cboEstadoInv.ValueMember = "Estado";
            cboEstadoInv.SelectedIndex = 0;
        }

        private int? GetSucursalSeleccionada()
        {
            if (cboSucursalInv.SelectedItem is SucursalLite s)
            {
                if (s.IdSucursal == 0)
                    return null;
                return s.IdSucursal;
            }
            return null;
        }

        private int? GetEstadoInventarioSeleccionado()
        {
            if (cboEstadoInv.SelectedItem is EstadoInventarioOption e)
                return e.Estado;
            return null;
        }

        private bool GetSoloCritico()
        {
            return chkSoloCritico.Checked;
        }

        private void btnAplicarInv_Click(object sender, EventArgs e)
        {
            CargarDashboard();
        }

        private void CargarDashboard()
        {
            var suc = GetSucursalSeleccionada();
            var est = GetEstadoInventarioSeleccionado();
            var soloCrit = GetSoloCritico();

            var kpi = _repo.CalcularKpis(suc, est, soloCrit);
            lblValorInventarioTotal.Text = "Q " + kpi.ValorInventarioTotal.ToString("0.00");
            lblItemsCriticos.Text = kpi.ItemsCriticos.ToString();
            lblMasCritico.Text = kpi.MaterialMasCritico;

            var valores = _repo.ObtenerValorInventarioPorSucursal(suc, est);
            chartValorSucursal.Series[0].Points.Clear();
            foreach (var row in valores.OrderByDescending(x => x.ValorInventario))
            {
                chartValorSucursal.Series[0].Points.AddXY(row.NombreSucursal, row.ValorInventario);
            }

            var criticos = _repo.ObtenerCriticos(suc, est, soloCrit);
            dgvCriticos.AutoGenerateColumns = false;
            dgvCriticos.DataSource = criticos;
        }

        private void btnGenerarReporteInv_Click(object sender, EventArgs e)
        {
            var suc = GetSucursalSeleccionada();
            var est = GetEstadoInventarioSeleccionado();
            var soloCrit = GetSoloCritico();

            Debug.WriteLine($"Reporte inventario filtros => suc:{(suc.HasValue ? suc.Value.ToString() : "Todas")} / est:{(est.HasValue ? est.Value.ToString() : "Todos")} / crit:{soloCrit}");
            MessageBox.Show("Aquí se abriría el reporte operativo de Inventario con esos filtros.");
        }
    }
}
