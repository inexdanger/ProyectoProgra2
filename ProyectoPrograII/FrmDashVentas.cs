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
    public partial class FrmDashVentas : KryptonForm
    {
        private readonly DashVentasDatos _repo = new DashVentasDatos();

        public FrmDashVentas()
        {
            InitializeComponent();
            CargarSucursales();
            InicializarFiltros();
            CargarDashboard();
        }

        private void InicializarFiltros()
        {
            dtInicio.Value = DateTime.Today.AddDays(-30);
            dtFin.Value = DateTime.Today;
        }

        private void CargarSucursales()
        {
            var sucs = _repo.ListarSucursales();

            var todas = new SucursalLite
            {
                IdSucursal = 0,
                NombreSucursal = "-- Todas --"
            };

            var binding = new List<SucursalLite>();
            binding.Add(todas);
            binding.AddRange(sucs);

            cboSucursal.DataSource = binding;
            cboSucursal.DisplayMember = "NombreSucursal";
            cboSucursal.ValueMember = "IdSucursal";
            cboSucursal.SelectedIndex = 0;
        }

        private int? GetSucursalSeleccionada()
        {
            if (cboSucursal.SelectedItem is SucursalLite s)
            {
                if (s.IdSucursal == 0)
                    return null; 
                return s.IdSucursal;
            }
            return null;
        }

        private void btnAplicar_Click(object sender, EventArgs e)
        {
            CargarDashboard();
        }

        private void CargarDashboard()
        {
            var fini = dtInicio.Value.Date;
            var ffin = dtFin.Value.Date;
            var suc = GetSucursalSeleccionada();

            var kpi = _repo.ObtenerKpis(fini, ffin, suc);
            lblTotalVendido.Text = "Q " + kpi.TotalVendido.ToString("0.00");
            lblCantidadVentas.Text = kpi.CantidadVentas.ToString();
            lblTicketPromedio.Text = "Q " + kpi.TicketPromedio.ToString("0.00");

            var porSucursal = _repo.ObtenerVentasPorSucursal(fini, ffin, suc);
            chartSucursal.Series[0].Points.Clear();
            foreach (var row in porSucursal)
            {
                chartSucursal.Series[0].Points.AddXY(row.NombreSucursal, row.TotalVendido);
            }

            var topMat = _repo.ObtenerTopMateriales(fini, ffin, suc);
            chartTopMaterial.Series[0].Points.Clear();
            foreach (var row in topMat.OrderByDescending(x => x.MontoGenerado))
            {
                chartTopMaterial.Series[0].Points.AddXY(row.Material, row.MontoGenerado);
            }
        }

        private void btnGenerarReporte_Click(object sender, EventArgs e)
        {
            var fini = dtInicio.Value.Date;
            var ffin = dtFin.Value.Date;
            var suc = GetSucursalSeleccionada();

            Debug.WriteLine($"Generar reporte con filtros => {fini:yyyy-MM-dd} / {ffin:yyyy-MM-dd} / suc:{(suc.HasValue ? suc.Value.ToString() : "Todas")}");
            MessageBox.Show("Aquí se abriría el reporte operativo de Ventas con esos filtros.");
        }
    }
}
