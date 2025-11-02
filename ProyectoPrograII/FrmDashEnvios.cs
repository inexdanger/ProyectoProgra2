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
    public partial class FrmDashEnvios : KryptonForm
    {
        private readonly DashEnviosDatos _repo = new DashEnviosDatos();

        public FrmDashEnvios()
        {
            InitializeComponent();
            CargarEstados();
            InicializarFiltros();
            CargarDashboard();
        }

        private void InicializarFiltros()
        {
            dtInicioEnvio.Value = DateTime.Today.AddDays(-30);
            dtFinEnvio.Value = DateTime.Today;
        }

        private void CargarEstados()
        {
            var estados = _repo.ListarEstadosEnvio();
            cboEstadoEnvio.DataSource = estados;
            cboEstadoEnvio.DisplayMember = "Descripcion";
            cboEstadoEnvio.ValueMember = "Estado";
            cboEstadoEnvio.SelectedIndex = 0;
        }

        private int? GetEstadoSeleccionado()
        {
            if (cboEstadoEnvio.SelectedItem is EstadoEnvioOption opt)
                return opt.Estado;
            return null;
        }

        private void btnAplicarEnvio_Click(object sender, EventArgs e)
        {
            CargarDashboard();
        }

        private void CargarDashboard()
        {
            var fini = dtInicioEnvio.Value.Date;
            var ffin = dtFinEnvio.Value.Date;
            var est = GetEstadoSeleccionado();

            var kpi = _repo.ObtenerKpis(fini, ffin, est);
            lblTotalEnvios.Text = kpi.TotalEnvios.ToString();
            lblCostoTotal.Text = "Q " + kpi.CostoTotal.ToString("0.00");
            lblCostoPromedio.Text = "Q " + kpi.CostoPromedio.ToString("0.00");

            var porVehiculo = _repo.ObtenerEnviosPorVehiculo(fini, ffin, est);
            chartVehiculo.Series[0].Points.Clear();
            foreach (var row in porVehiculo.OrderByDescending(x => x.CantidadEnvios))
            {
                chartVehiculo.Series[0].Points.AddXY(row.VehiculoAsignado, row.CantidadEnvios);
            }
        }

        private void btnGenerarReporteEnvio_Click(object sender, EventArgs e)
        {
            var fini = dtInicioEnvio.Value.Date;
            var ffin = dtFinEnvio.Value.Date;
            var est = GetEstadoSeleccionado();

            Debug.WriteLine($"Reporte envíos filtros => {fini:yyyy-MM-dd} / {ffin:yyyy-MM-dd} / estado:{(est.HasValue ? est.Value.ToString() : "Todos")}");
            MessageBox.Show("Aquí se abriría el reporte operativo de Envíos con esos filtros.");
        }
    }
}
