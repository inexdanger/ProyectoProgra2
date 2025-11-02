using System.Windows.Forms;
using Krypton.Toolkit;

namespace ProyectoPrograII
{
    partial class FrmReporteInventario
    {
        private KryptonPanel panelTop;
        private KryptonLabel lblSucursal;
        private ComboBox cboSucursal;
        private KryptonCheckBox chkSoloFaltantes;
        private KryptonButton btnVerReporte;

        private Panel reportHost;

        private void InitializeComponent()
        {
            this.panelTop = new KryptonPanel();
            this.lblSucursal = new KryptonLabel();
            this.cboSucursal = new ComboBox();
            this.chkSoloFaltantes = new KryptonCheckBox();
            this.btnVerReporte = new KryptonButton();
            this.reportHost = new Panel();

            ((System.ComponentModel.ISupportInitialize)(this.panelTop)).BeginInit();
            this.panelTop.SuspendLayout();

            this.Text = "Reporte de Inventario";
            this.ClientSize = new System.Drawing.Size(1100, 650);

            this.panelTop.Dock = DockStyle.Top;
            this.panelTop.Height = 64;

            this.lblSucursal.Text = "Sucursal:";
            this.lblSucursal.Location = new System.Drawing.Point(12, 20);

            this.cboSucursal.Location = new System.Drawing.Point(75, 18);
            this.cboSucursal.Width = 260;
            this.cboSucursal.DropDownStyle = ComboBoxStyle.DropDownList;

            this.chkSoloFaltantes.Text = "Solo faltantes (< Stock Mínimo)";
            this.chkSoloFaltantes.Location = new System.Drawing.Point(350, 20);

            this.btnVerReporte.Text = "Ver reporte";
            this.btnVerReporte.Location = new System.Drawing.Point(580, 16);
            this.btnVerReporte.Width = 110;
            this.btnVerReporte.Click += new System.EventHandler(this.btnVerReporte_Click);

            this.panelTop.Controls.Add(this.lblSucursal);
            this.panelTop.Controls.Add(this.cboSucursal);
            this.panelTop.Controls.Add(this.chkSoloFaltantes);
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
