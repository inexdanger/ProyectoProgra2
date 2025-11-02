using System.Windows.Forms;
using Krypton.Toolkit;

namespace ProyectoPrograII
{
    partial class FrmReporteVentas
    {
        private KryptonPanel panelTop;
        private KryptonLabel lblDesde;
        private DateTimePicker dtDesde;
        private KryptonLabel lblHasta;
        private DateTimePicker dtHasta;
        private KryptonLabel lblCliente;
        private ComboBox cboCliente;
        private KryptonButton btnVerReporte;

        private Panel reportHost;

        private void InitializeComponent()
        {
            this.panelTop = new KryptonPanel();
            this.lblDesde = new KryptonLabel();
            this.dtDesde = new DateTimePicker();
            this.lblHasta = new KryptonLabel();
            this.dtHasta = new DateTimePicker();
            this.lblCliente = new KryptonLabel();
            this.cboCliente = new ComboBox();
            this.btnVerReporte = new KryptonButton();
            this.reportHost = new Panel();

            ((System.ComponentModel.ISupportInitialize)(this.panelTop)).BeginInit();
            this.panelTop.SuspendLayout();

            this.Text = "Reporte de Ventas";
            this.ClientSize = new System.Drawing.Size(1100, 650);

            this.panelTop.Dock = DockStyle.Top;
            this.panelTop.Height = 64;

            this.lblDesde.Text = "Desde:";
            this.lblDesde.Location = new System.Drawing.Point(12, 20);

            this.dtDesde.Location = new System.Drawing.Point(65, 18);
            this.dtDesde.Width = 130;
            this.dtDesde.Format = DateTimePickerFormat.Short;

            this.lblHasta.Text = "Hasta:";
            this.lblHasta.Location = new System.Drawing.Point(205, 20);

            this.dtHasta.Location = new System.Drawing.Point(255, 18);
            this.dtHasta.Width = 130;
            this.dtHasta.Format = DateTimePickerFormat.Short;

            this.lblCliente.Text = "Cliente:";
            this.lblCliente.Location = new System.Drawing.Point(395, 20);

            this.cboCliente.Location = new System.Drawing.Point(450, 18);
            this.cboCliente.Width = 240;
            this.cboCliente.DropDownStyle = ComboBoxStyle.DropDownList;

            this.btnVerReporte.Text = "Ver reporte";
            this.btnVerReporte.Location = new System.Drawing.Point(700, 16);
            this.btnVerReporte.Width = 110;
            this.btnVerReporte.Click += new System.EventHandler(this.btnVerReporte_Click);

            this.panelTop.Controls.Add(this.lblDesde);
            this.panelTop.Controls.Add(this.dtDesde);
            this.panelTop.Controls.Add(this.lblHasta);
            this.panelTop.Controls.Add(this.dtHasta);
            this.panelTop.Controls.Add(this.lblCliente);
            this.panelTop.Controls.Add(this.cboCliente);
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
