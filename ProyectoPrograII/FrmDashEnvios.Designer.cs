namespace ProyectoPrograII
{
    partial class FrmDashEnvios
    {
        private System.ComponentModel.IContainer components = null;

        private Krypton.Toolkit.KryptonPanel pnlTopEnvio;
        private Krypton.Toolkit.KryptonLabel lblIniEnv;
        private Krypton.Toolkit.KryptonLabel lblFinEnv;
        private Krypton.Toolkit.KryptonLabel lblEstadoEnv;
        private System.Windows.Forms.DateTimePicker dtInicioEnvio;
        private System.Windows.Forms.DateTimePicker dtFinEnvio;
        private System.Windows.Forms.ComboBox cboEstadoEnvio;
        private Krypton.Toolkit.KryptonButton btnAplicarEnvio;
        private Krypton.Toolkit.KryptonButton btnGenerarReporteEnvio;

        private Krypton.Toolkit.KryptonPanel pnlKpiEnvio;
        private Krypton.Toolkit.KryptonLabel lblKpiTotalEnv;
        private Krypton.Toolkit.KryptonLabel lblKpiCostoTotal;
        private Krypton.Toolkit.KryptonLabel lblKpiCostoProm;
        private Krypton.Toolkit.KryptonLabel lblTotalEnvios;
        private Krypton.Toolkit.KryptonLabel lblCostoTotal;
        private Krypton.Toolkit.KryptonLabel lblCostoPromedio;

        private System.Windows.Forms.DataVisualization.Charting.Chart chartVehiculo;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();

            this.pnlTopEnvio = new Krypton.Toolkit.KryptonPanel();
            this.lblIniEnv = new Krypton.Toolkit.KryptonLabel();
            this.lblFinEnv = new Krypton.Toolkit.KryptonLabel();
            this.lblEstadoEnv = new Krypton.Toolkit.KryptonLabel();
            this.dtInicioEnvio = new System.Windows.Forms.DateTimePicker();
            this.dtFinEnvio = new System.Windows.Forms.DateTimePicker();
            this.cboEstadoEnvio = new System.Windows.Forms.ComboBox();
            this.btnAplicarEnvio = new Krypton.Toolkit.KryptonButton();
            this.btnGenerarReporteEnvio = new Krypton.Toolkit.KryptonButton();

            this.pnlKpiEnvio = new Krypton.Toolkit.KryptonPanel();
            this.lblKpiTotalEnv = new Krypton.Toolkit.KryptonLabel();
            this.lblKpiCostoTotal = new Krypton.Toolkit.KryptonLabel();
            this.lblKpiCostoProm = new Krypton.Toolkit.KryptonLabel();
            this.lblTotalEnvios = new Krypton.Toolkit.KryptonLabel();
            this.lblCostoTotal = new Krypton.Toolkit.KryptonLabel();
            this.lblCostoPromedio = new Krypton.Toolkit.KryptonLabel();

            this.chartVehiculo = new System.Windows.Forms.DataVisualization.Charting.Chart();

            ((System.ComponentModel.ISupportInitialize)(this.pnlTopEnvio)).BeginInit();
            this.pnlTopEnvio.SuspendLayout();

            ((System.ComponentModel.ISupportInitialize)(this.pnlKpiEnvio)).BeginInit();
            this.pnlKpiEnvio.SuspendLayout();

            ((System.ComponentModel.ISupportInitialize)(this.chartVehiculo)).BeginInit();

            this.SuspendLayout();

            this.Text = "Dashboard de Envíos";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Size = new System.Drawing.Size(900, 650);

            this.pnlTopEnvio.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTopEnvio.Height = 100;
            this.pnlTopEnvio.StateCommon.Color1 = System.Drawing.Color.FromArgb(32, 37, 45);
            this.pnlTopEnvio.StateCommon.Color2 = System.Drawing.Color.FromArgb(32, 37, 45);

            this.lblIniEnv.Location = new System.Drawing.Point(20, 15);
            this.lblIniEnv.StateCommon.ShortText.Color1 = System.Drawing.Color.White;
            this.lblIniEnv.StateCommon.ShortText.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblIniEnv.Text = "Fecha inicio:";

            this.dtInicioEnvio.Location = new System.Drawing.Point(20, 40);
            this.dtInicioEnvio.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtInicioEnvio.Width = 110;

            this.lblFinEnv.Location = new System.Drawing.Point(150, 15);
            this.lblFinEnv.StateCommon.ShortText.Color1 = System.Drawing.Color.White;
            this.lblFinEnv.StateCommon.ShortText.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblFinEnv.Text = "Fecha fin:";

            this.dtFinEnvio.Location = new System.Drawing.Point(150, 40);
            this.dtFinEnvio.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtFinEnvio.Width = 110;

            this.lblEstadoEnv.Location = new System.Drawing.Point(280, 15);
            this.lblEstadoEnv.StateCommon.ShortText.Color1 = System.Drawing.Color.White;
            this.lblEstadoEnv.StateCommon.ShortText.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblEstadoEnv.Text = "Estado:";

            this.cboEstadoEnvio.Location = new System.Drawing.Point(280, 40);
            this.cboEstadoEnvio.Width = 170;
            this.cboEstadoEnvio.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;

            this.btnAplicarEnvio.Location = new System.Drawing.Point(470, 35);
            this.btnAplicarEnvio.Size = new System.Drawing.Size(120, 35);
            this.btnAplicarEnvio.Text = "Aplicar filtros";
            this.btnAplicarEnvio.Click += new System.EventHandler(this.btnAplicarEnvio_Click);

            this.btnGenerarReporteEnvio.Location = new System.Drawing.Point(600, 35);
            this.btnGenerarReporteEnvio.Size = new System.Drawing.Size(160, 35);
            this.btnGenerarReporteEnvio.Text = "Generar Reporte";
            this.btnGenerarReporteEnvio.Click += new System.EventHandler(this.btnGenerarReporteEnvio_Click);

            this.pnlTopEnvio.Controls.Add(this.lblIniEnv);
            this.pnlTopEnvio.Controls.Add(this.dtInicioEnvio);
            this.pnlTopEnvio.Controls.Add(this.lblFinEnv);
            this.pnlTopEnvio.Controls.Add(this.dtFinEnvio);
            this.pnlTopEnvio.Controls.Add(this.lblEstadoEnv);
            this.pnlTopEnvio.Controls.Add(this.cboEstadoEnvio);
            this.pnlTopEnvio.Controls.Add(this.btnAplicarEnvio);
            this.pnlTopEnvio.Controls.Add(this.btnGenerarReporteEnvio);

            this.pnlKpiEnvio.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlKpiEnvio.Height = 120;
            this.pnlKpiEnvio.StateCommon.Color1 = System.Drawing.Color.FromArgb(45, 50, 60);
            this.pnlKpiEnvio.StateCommon.Color2 = System.Drawing.Color.FromArgb(45, 50, 60);

            this.lblKpiTotalEnv.Location = new System.Drawing.Point(30, 20);
            this.lblKpiTotalEnv.StateCommon.ShortText.Color1 = System.Drawing.Color.White;
            this.lblKpiTotalEnv.StateCommon.ShortText.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblKpiTotalEnv.Text = "Total Envíos:";

            this.lblKpiCostoTotal.Location = new System.Drawing.Point(220, 20);
            this.lblKpiCostoTotal.StateCommon.ShortText.Color1 = System.Drawing.Color.White;
            this.lblKpiCostoTotal.StateCommon.ShortText.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblKpiCostoTotal.Text = "Costo Total (Q):";

            this.lblKpiCostoProm.Location = new System.Drawing.Point(420, 20);
            this.lblKpiCostoProm.StateCommon.ShortText.Color1 = System.Drawing.Color.White;
            this.lblKpiCostoProm.StateCommon.ShortText.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblKpiCostoProm.Text = "Costo Promedio (Q):";

            this.lblTotalEnvios.Location = new System.Drawing.Point(30, 50);
            this.lblTotalEnvios.StateCommon.ShortText.Color1 = System.Drawing.Color.White;
            this.lblTotalEnvios.StateCommon.ShortText.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTotalEnvios.Text = "0";

            this.lblCostoTotal.Location = new System.Drawing.Point(220, 50);
            this.lblCostoTotal.StateCommon.ShortText.Color1 = System.Drawing.Color.White;
            this.lblCostoTotal.StateCommon.ShortText.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblCostoTotal.Text = "Q 0.00";

            this.lblCostoPromedio.Location = new System.Drawing.Point(420, 50);
            this.lblCostoPromedio.StateCommon.ShortText.Color1 = System.Drawing.Color.White;
            this.lblCostoPromedio.StateCommon.ShortText.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblCostoPromedio.Text = "Q 0.00";

            this.pnlKpiEnvio.Controls.Add(this.lblKpiTotalEnv);
            this.pnlKpiEnvio.Controls.Add(this.lblKpiCostoTotal);
            this.pnlKpiEnvio.Controls.Add(this.lblKpiCostoProm);
            this.pnlKpiEnvio.Controls.Add(this.lblTotalEnvios);
            this.pnlKpiEnvio.Controls.Add(this.lblCostoTotal);
            this.pnlKpiEnvio.Controls.Add(this.lblCostoPromedio);

            this.chartVehiculo.Location = new System.Drawing.Point(20, 240);
            this.chartVehiculo.Size = new System.Drawing.Size(840, 360);
            this.chartVehiculo.ChartAreas.Add("ChartArea1");
            this.chartVehiculo.Series.Add("Series1");
            this.chartVehiculo.Series["Series1"].ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Column;
            this.chartVehiculo.Titles.Add("Envíos por Vehículo Asignado");

            this.Controls.Add(this.chartVehiculo);
            this.Controls.Add(this.pnlKpiEnvio);
            this.Controls.Add(this.pnlTopEnvio);

            ((System.ComponentModel.ISupportInitialize)(this.pnlTopEnvio)).EndInit();
            this.pnlTopEnvio.ResumeLayout(false);
            this.pnlTopEnvio.PerformLayout();

            ((System.ComponentModel.ISupportInitialize)(this.pnlKpiEnvio)).EndInit();
            this.pnlKpiEnvio.ResumeLayout(false);
            this.pnlKpiEnvio.PerformLayout();

            ((System.ComponentModel.ISupportInitialize)(this.chartVehiculo)).EndInit();

            this.ResumeLayout(false);
        }
    }
}
