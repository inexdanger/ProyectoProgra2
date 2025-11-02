using System.Windows.Forms;
using Krypton.Toolkit;

namespace ProyectoPrograII
{
    partial class FrmReportePagos
    {
        private KryptonPanel panelTop;
        private KryptonLabel lblTipo;
        private ComboBox cboTipo;
        private KryptonLabel lblDesde;
        private DateTimePicker dtDesde;
        private KryptonLabel lblHasta;
        private DateTimePicker dtHasta;
        private KryptonButton btnVerReporte;

        private Panel reportHost;

        private void InitializeComponent()
        {
            this.panelTop = new KryptonPanel();
            this.lblTipo = new KryptonLabel();
            this.cboTipo = new ComboBox();
            this.lblDesde = new KryptonLabel();
            this.dtDesde = new DateTimePicker();
            this.lblHasta = new KryptonLabel();
            this.dtHasta = new DateTimePicker();
            this.btnVerReporte = new KryptonButton();
            this.reportHost = new Panel();

            ((System.ComponentModel.ISupportInitialize)(this.panelTop)).BeginInit();
            this.panelTop.SuspendLayout();

            this.Text = "Reporte de Pagos";
            this.ClientSize = new System.Drawing.Size(1100, 650);

            this.panelTop.Dock = DockStyle.Top;
            this.panelTop.Height = 64;

            this.lblTipo.Text = "Tipo:";
            this.lblTipo.Location = new System.Drawing.Point(12, 20);

            this.cboTipo.Location = new System.Drawing.Point(55, 18);
            this.cboTipo.Width = 160;
            this.cboTipo.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cboTipo.Items.AddRange(new object[] { "Clientes", "Distribuidores", "Empleados" });

            this.lblDesde.Text = "Desde:";
            this.lblDesde.Location = new System.Drawing.Point(230, 20);

            this.dtDesde.Location = new System.Drawing.Point(280, 18);
            this.dtDesde.Width = 120;
            this.dtDesde.Format = DateTimePickerFormat.Short;

            this.lblHasta.Text = "Hasta:";
            this.lblHasta.Location = new System.Drawing.Point(410, 20);

            this.dtHasta.Location = new System.Drawing.Point(460, 18);
            this.dtHasta.Width = 120;
            this.dtHasta.Format = DateTimePickerFormat.Short;

            this.btnVerReporte.Text = "Ver reporte";
            this.btnVerReporte.Location = new System.Drawing.Point(590, 16);
            this.btnVerReporte.Width = 110;
            this.btnVerReporte.Click += new System.EventHandler(this.btnVerReporte_Click);

            this.panelTop.Controls.Add(this.lblTipo);
            this.panelTop.Controls.Add(this.cboTipo);
            this.panelTop.Controls.Add(this.lblDesde);
            this.panelTop.Controls.Add(this.dtDesde);
            this.panelTop.Controls.Add(this.lblHasta);
            this.panelTop.Controls.Add(this.dtHasta);
            this.panelTop.Controls.Add(this.btnVerReporte);

            this.reportHost.Dock = DockStyle.Fill;
            this.reportHost.BackColor = System.Drawing.Color.White;

            this.Controls.Add(this.reportHost);
            this.Controls.Add(this.panelTop);

            ((System.ComponentModel.ISupportInitialize)(this.panelTop)).EndInit();
            this.panelTop.ResumeLayout(false);
            this.panelTop.PerformLayout();
        }
    }
}
