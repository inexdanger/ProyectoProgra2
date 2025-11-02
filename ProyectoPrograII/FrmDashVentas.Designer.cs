namespace ProyectoPrograII
{
    partial class FrmDashVentas
    {
        private System.ComponentModel.IContainer components = null;
        private Krypton.Toolkit.KryptonPanel pnlTop;
        private Krypton.Toolkit.KryptonLabel kryptonLabel1;
        private Krypton.Toolkit.KryptonLabel kryptonLabel2;
        private Krypton.Toolkit.KryptonLabel kryptonLabel3;
        private System.Windows.Forms.DateTimePicker dtInicio;
        private System.Windows.Forms.DateTimePicker dtFin;
        private System.Windows.Forms.ComboBox cboSucursal;
        private Krypton.Toolkit.KryptonButton btnAplicar;
        private Krypton.Toolkit.KryptonButton btnGenerarReporte;

        private Krypton.Toolkit.KryptonPanel pnlKpi;
        private Krypton.Toolkit.KryptonLabel lblTotalVendido;
        private Krypton.Toolkit.KryptonLabel lblCantidadVentas;
        private Krypton.Toolkit.KryptonLabel lblTicketPromedio;
        private Krypton.Toolkit.KryptonLabel lblKpi1;
        private Krypton.Toolkit.KryptonLabel lblKpi2;
        private Krypton.Toolkit.KryptonLabel lblKpi3;

        private System.Windows.Forms.DataVisualization.Charting.Chart chartSucursal;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartTopMaterial;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();

            this.pnlTop = new Krypton.Toolkit.KryptonPanel();
            this.kryptonLabel1 = new Krypton.Toolkit.KryptonLabel();
            this.kryptonLabel2 = new Krypton.Toolkit.KryptonLabel();
            this.kryptonLabel3 = new Krypton.Toolkit.KryptonLabel();
            this.dtInicio = new System.Windows.Forms.DateTimePicker();
            this.dtFin = new System.Windows.Forms.DateTimePicker();
            this.cboSucursal = new System.Windows.Forms.ComboBox();
            this.btnAplicar = new Krypton.Toolkit.KryptonButton();
            this.btnGenerarReporte = new Krypton.Toolkit.KryptonButton();

            this.pnlKpi = new Krypton.Toolkit.KryptonPanel();
            this.lblKpi1 = new Krypton.Toolkit.KryptonLabel();
            this.lblKpi2 = new Krypton.Toolkit.KryptonLabel();
            this.lblKpi3 = new Krypton.Toolkit.KryptonLabel();
            this.lblTotalVendido = new Krypton.Toolkit.KryptonLabel();
            this.lblCantidadVentas = new Krypton.Toolkit.KryptonLabel();
            this.lblTicketPromedio = new Krypton.Toolkit.KryptonLabel();

            this.chartSucursal = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.chartTopMaterial = new System.Windows.Forms.DataVisualization.Charting.Chart();

            ((System.ComponentModel.ISupportInitialize)(this.pnlTop)).BeginInit();
            this.pnlTop.SuspendLayout();

            ((System.ComponentModel.ISupportInitialize)(this.pnlKpi)).BeginInit();
            this.pnlKpi.SuspendLayout();

            ((System.ComponentModel.ISupportInitialize)(this.chartSucursal)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartTopMaterial)).BeginInit();

            this.SuspendLayout();

            this.Text = "Dashboard de Ventas";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Size = new System.Drawing.Size(1100, 700);

            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Height = 100;
            this.pnlTop.StateCommon.Color1 = System.Drawing.Color.FromArgb(32, 37, 45);
            this.pnlTop.StateCommon.Color2 = System.Drawing.Color.FromArgb(32, 37, 45);

            this.kryptonLabel1.Location = new System.Drawing.Point(20, 15);
            this.kryptonLabel1.StateCommon.ShortText.Color1 = System.Drawing.Color.White;
            this.kryptonLabel1.StateCommon.ShortText.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.kryptonLabel1.Text = "Fecha inicio:";

            this.dtInicio.Location = new System.Drawing.Point(20, 40);
            this.dtInicio.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtInicio.Width = 120;

            this.kryptonLabel2.Location = new System.Drawing.Point(160, 15);
            this.kryptonLabel2.StateCommon.ShortText.Color1 = System.Drawing.Color.White;
            this.kryptonLabel2.StateCommon.ShortText.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.kryptonLabel2.Text = "Fecha fin:";

            this.dtFin.Location = new System.Drawing.Point(160, 40);
            this.dtFin.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtFin.Width = 120;

            this.kryptonLabel3.Location = new System.Drawing.Point(300, 15);
            this.kryptonLabel3.StateCommon.ShortText.Color1 = System.Drawing.Color.White;
            this.kryptonLabel3.StateCommon.ShortText.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.kryptonLabel3.Text = "Sucursal:";

            this.cboSucursal.Location = new System.Drawing.Point(300, 40);
            this.cboSucursal.Width = 200;
            this.cboSucursal.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;

            this.btnAplicar.Location = new System.Drawing.Point(520, 35);
            this.btnAplicar.Size = new System.Drawing.Size(120, 35);
            this.btnAplicar.Text = "Aplicar filtros";
            this.btnAplicar.Click += new System.EventHandler(this.btnAplicar_Click);

            this.btnGenerarReporte.Location = new System.Drawing.Point(650, 35);
            this.btnGenerarReporte.Size = new System.Drawing.Size(160, 35);
            this.btnGenerarReporte.Text = "Generar Reporte";
            this.btnGenerarReporte.Click += new System.EventHandler(this.btnGenerarReporte_Click);

            this.pnlTop.Controls.Add(this.kryptonLabel1);
            this.pnlTop.Controls.Add(this.dtInicio);
            this.pnlTop.Controls.Add(this.kryptonLabel2);
            this.pnlTop.Controls.Add(this.dtFin);
            this.pnlTop.Controls.Add(this.kryptonLabel3);
            this.pnlTop.Controls.Add(this.cboSucursal);
            this.pnlTop.Controls.Add(this.btnAplicar);
            this.pnlTop.Controls.Add(this.btnGenerarReporte);

            this.pnlKpi.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlKpi.Height = 120;
            this.pnlKpi.StateCommon.Color1 = System.Drawing.Color.FromArgb(45, 50, 60);
            this.pnlKpi.StateCommon.Color2 = System.Drawing.Color.FromArgb(45, 50, 60);

            this.lblKpi1.Location = new System.Drawing.Point(30, 20);
            this.lblKpi1.StateCommon.ShortText.Color1 = System.Drawing.Color.White;
            this.lblKpi1.StateCommon.ShortText.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblKpi1.Text = "Total Vendido (Q):";

            this.lblKpi2.Location = new System.Drawing.Point(300, 20);
            this.lblKpi2.StateCommon.ShortText.Color1 = System.Drawing.Color.White;
            this.lblKpi2.StateCommon.ShortText.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblKpi2.Text = "Cantidad Ventas:";

            this.lblKpi3.Location = new System.Drawing.Point(540, 20);
            this.lblKpi3.StateCommon.ShortText.Color1 = System.Drawing.Color.White;
            this.lblKpi3.StateCommon.ShortText.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblKpi3.Text = "Ticket Promedio (Q):";

            this.lblTotalVendido.Location = new System.Drawing.Point(30, 50);
            this.lblTotalVendido.StateCommon.ShortText.Color1 = System.Drawing.Color.White;
            this.lblTotalVendido.StateCommon.ShortText.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTotalVendido.Text = "Q 0.00";

            this.lblCantidadVentas.Location = new System.Drawing.Point(300, 50);
            this.lblCantidadVentas.StateCommon.ShortText.Color1 = System.Drawing.Color.White;
            this.lblCantidadVentas.StateCommon.ShortText.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblCantidadVentas.Text = "0";

            this.lblTicketPromedio.Location = new System.Drawing.Point(540, 50);
            this.lblTicketPromedio.StateCommon.ShortText.Color1 = System.Drawing.Color.White;
            this.lblTicketPromedio.StateCommon.ShortText.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTicketPromedio.Text = "Q 0.00";

            this.pnlKpi.Controls.Add(this.lblKpi1);
            this.pnlKpi.Controls.Add(this.lblKpi2);
            this.pnlKpi.Controls.Add(this.lblKpi3);
            this.pnlKpi.Controls.Add(this.lblTotalVendido);
            this.pnlKpi.Controls.Add(this.lblCantidadVentas);
            this.pnlKpi.Controls.Add(this.lblTicketPromedio);

            this.chartSucursal.Location = new System.Drawing.Point(20, 240);
            this.chartSucursal.Size = new System.Drawing.Size(500, 400);
            this.chartSucursal.ChartAreas.Add("ChartArea1");
            this.chartSucursal.Series.Add("Series1");
            this.chartSucursal.Series["Series1"].ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Column;
            this.chartSucursal.Titles.Add("Ventas por Sucursal");

            this.chartTopMaterial.Location = new System.Drawing.Point(560, 240);
            this.chartTopMaterial.Size = new System.Drawing.Size(500, 400);
            this.chartTopMaterial.ChartAreas.Add("ChartArea1");
            this.chartTopMaterial.Series.Add("Series1");
            this.chartTopMaterial.Series["Series1"].ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Bar;
            this.chartTopMaterial.Titles.Add("Top 5 Materiales más vendidos");

            this.Controls.Add(this.chartTopMaterial);
            this.Controls.Add(this.chartSucursal);
            this.Controls.Add(this.pnlKpi);
            this.Controls.Add(this.pnlTop);

            ((System.ComponentModel.ISupportInitialize)(this.pnlTop)).EndInit();
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();

            ((System.ComponentModel.ISupportInitialize)(this.pnlKpi)).EndInit();
            this.pnlKpi.ResumeLayout(false);
            this.pnlKpi.PerformLayout();

            ((System.ComponentModel.ISupportInitialize)(this.chartSucursal)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartTopMaterial)).EndInit();

            this.ResumeLayout(false);
        }
    }
}
