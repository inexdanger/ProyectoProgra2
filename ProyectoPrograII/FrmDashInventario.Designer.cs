namespace ProyectoPrograII
{
    partial class FrmDashInventario
    {
        private System.ComponentModel.IContainer components = null;

        private Krypton.Toolkit.KryptonPanel pnlTopInv;
        private Krypton.Toolkit.KryptonLabel lblSucInv;
        private Krypton.Toolkit.KryptonLabel lblEstInv;
        private System.Windows.Forms.ComboBox cboSucursalInv;
        private System.Windows.Forms.ComboBox cboEstadoInv;
        private System.Windows.Forms.CheckBox chkSoloCritico;
        private Krypton.Toolkit.KryptonButton btnAplicarInv;
        private Krypton.Toolkit.KryptonButton btnGenerarReporteInv;

        private Krypton.Toolkit.KryptonPanel pnlKpiInv;
        private Krypton.Toolkit.KryptonLabel lblKpiValorTotal;
        private Krypton.Toolkit.KryptonLabel lblKpiItemsCrit;
        private Krypton.Toolkit.KryptonLabel lblKpiMasCrit;
        private Krypton.Toolkit.KryptonLabel lblValorInventarioTotal;
        private Krypton.Toolkit.KryptonLabel lblItemsCriticos;
        private Krypton.Toolkit.KryptonLabel lblMasCritico;

        private System.Windows.Forms.DataVisualization.Charting.Chart chartValorSucursal;
        private System.Windows.Forms.DataGridView dgvCriticos;

        private System.Windows.Forms.DataGridViewTextBoxColumn colSucursal;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMaterial;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCantidad;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStockMin;
        private System.Windows.Forms.DataGridViewTextBoxColumn colFalta;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();

            this.pnlTopInv = new Krypton.Toolkit.KryptonPanel();
            this.lblSucInv = new Krypton.Toolkit.KryptonLabel();
            this.lblEstInv = new Krypton.Toolkit.KryptonLabel();
            this.cboSucursalInv = new System.Windows.Forms.ComboBox();
            this.cboEstadoInv = new System.Windows.Forms.ComboBox();
            this.chkSoloCritico = new System.Windows.Forms.CheckBox();
            this.btnAplicarInv = new Krypton.Toolkit.KryptonButton();
            this.btnGenerarReporteInv = new Krypton.Toolkit.KryptonButton();

            this.pnlKpiInv = new Krypton.Toolkit.KryptonPanel();
            this.lblKpiValorTotal = new Krypton.Toolkit.KryptonLabel();
            this.lblKpiItemsCrit = new Krypton.Toolkit.KryptonLabel();
            this.lblKpiMasCrit = new Krypton.Toolkit.KryptonLabel();
            this.lblValorInventarioTotal = new Krypton.Toolkit.KryptonLabel();
            this.lblItemsCriticos = new Krypton.Toolkit.KryptonLabel();
            this.lblMasCritico = new Krypton.Toolkit.KryptonLabel();

            this.chartValorSucursal = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.dgvCriticos = new System.Windows.Forms.DataGridView();

            this.colSucursal = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMaterial = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCantidad = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStockMin = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colFalta = new System.Windows.Forms.DataGridViewTextBoxColumn();

            ((System.ComponentModel.ISupportInitialize)(this.pnlTopInv)).BeginInit();
            this.pnlTopInv.SuspendLayout();

            ((System.ComponentModel.ISupportInitialize)(this.pnlKpiInv)).BeginInit();
            this.pnlKpiInv.SuspendLayout();

            ((System.ComponentModel.ISupportInitialize)(this.chartValorSucursal)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCriticos)).BeginInit();

            this.SuspendLayout();

            this.Text = "Dashboard de Inventario";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Size = new System.Drawing.Size(1100, 700);

            this.pnlTopInv.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTopInv.Height = 110;
            this.pnlTopInv.StateCommon.Color1 = System.Drawing.Color.FromArgb(32, 37, 45);
            this.pnlTopInv.StateCommon.Color2 = System.Drawing.Color.FromArgb(32, 37, 45);

            this.lblSucInv.Location = new System.Drawing.Point(20, 15);
            this.lblSucInv.StateCommon.ShortText.Color1 = System.Drawing.Color.White;
            this.lblSucInv.StateCommon.ShortText.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblSucInv.Text = "Sucursal:";

            this.cboSucursalInv.Location = new System.Drawing.Point(20, 40);
            this.cboSucursalInv.Width = 180;
            this.cboSucursalInv.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;

            this.lblEstInv.Location = new System.Drawing.Point(220, 15);
            this.lblEstInv.StateCommon.ShortText.Color1 = System.Drawing.Color.White;
            this.lblEstInv.StateCommon.ShortText.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblEstInv.Text = "Estado:";

            this.cboEstadoInv.Location = new System.Drawing.Point(220, 40);
            this.cboEstadoInv.Width = 150;
            this.cboEstadoInv.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;

            this.chkSoloCritico.Location = new System.Drawing.Point(390, 43);
            this.chkSoloCritico.ForeColor = System.Drawing.Color.White;
            this.chkSoloCritico.Text = "Solo stock crítico";
            this.chkSoloCritico.AutoSize = true;
            this.chkSoloCritico.BackColor = System.Drawing.Color.Transparent;

            this.btnAplicarInv.Location = new System.Drawing.Point(540, 35);
            this.btnAplicarInv.Size = new System.Drawing.Size(130, 35);
            this.btnAplicarInv.Text = "Aplicar filtros";
            this.btnAplicarInv.Click += new System.EventHandler(this.btnAplicarInv_Click);

            this.btnGenerarReporteInv.Location = new System.Drawing.Point(680, 35);
            this.btnGenerarReporteInv.Size = new System.Drawing.Size(170, 35);
            this.btnGenerarReporteInv.Text = "Generar Reporte";
            this.btnGenerarReporteInv.Click += new System.EventHandler(this.btnGenerarReporteInv_Click);

            this.pnlTopInv.Controls.Add(this.lblSucInv);
            this.pnlTopInv.Controls.Add(this.cboSucursalInv);
            this.pnlTopInv.Controls.Add(this.lblEstInv);
            this.pnlTopInv.Controls.Add(this.cboEstadoInv);
            this.pnlTopInv.Controls.Add(this.chkSoloCritico);
            this.pnlTopInv.Controls.Add(this.btnAplicarInv);
            this.pnlTopInv.Controls.Add(this.btnGenerarReporteInv);

            this.pnlKpiInv.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlKpiInv.Height = 130;
            this.pnlKpiInv.StateCommon.Color1 = System.Drawing.Color.FromArgb(45, 50, 60);
            this.pnlKpiInv.StateCommon.Color2 = System.Drawing.Color.FromArgb(45, 50, 60);

            this.lblKpiValorTotal.Location = new System.Drawing.Point(30, 20);
            this.lblKpiValorTotal.StateCommon.ShortText.Color1 = System.Drawing.Color.White;
            this.lblKpiValorTotal.StateCommon.ShortText.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblKpiValorTotal.Text = "Valor Inventario Total (Q):";

            this.lblKpiItemsCrit.Location = new System.Drawing.Point(340, 20);
            this.lblKpiItemsCrit.StateCommon.ShortText.Color1 = System.Drawing.Color.White;
            this.lblKpiItemsCrit.StateCommon.ShortText.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblKpiItemsCrit.Text = "Items Críticos:";

            this.lblKpiMasCrit.Location = new System.Drawing.Point(520, 20);
            this.lblKpiMasCrit.StateCommon.ShortText.Color1 = System.Drawing.Color.White;
            this.lblKpiMasCrit.StateCommon.ShortText.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblKpiMasCrit.Text = "Más Crítico:";

            this.lblValorInventarioTotal.Location = new System.Drawing.Point(30, 55);
            this.lblValorInventarioTotal.StateCommon.ShortText.Color1 = System.Drawing.Color.White;
            this.lblValorInventarioTotal.StateCommon.ShortText.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblValorInventarioTotal.Text = "Q 0.00";

            this.lblItemsCriticos.Location = new System.Drawing.Point(340, 55);
            this.lblItemsCriticos.StateCommon.ShortText.Color1 = System.Drawing.Color.White;
            this.lblItemsCriticos.StateCommon.ShortText.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblItemsCriticos.Text = "0";

            this.lblMasCritico.Location = new System.Drawing.Point(520, 55);
            this.lblMasCritico.StateCommon.ShortText.Color1 = System.Drawing.Color.White;
            this.lblMasCritico.StateCommon.ShortText.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblMasCritico.Text = "Ninguno";

            this.pnlKpiInv.Controls.Add(this.lblKpiValorTotal);
            this.pnlKpiInv.Controls.Add(this.lblKpiItemsCrit);
            this.pnlKpiInv.Controls.Add(this.lblKpiMasCrit);
            this.pnlKpiInv.Controls.Add(this.lblValorInventarioTotal);
            this.pnlKpiInv.Controls.Add(this.lblItemsCriticos);
            this.pnlKpiInv.Controls.Add(this.lblMasCritico);

            this.chartValorSucursal.Location = new System.Drawing.Point(20, 260);
            this.chartValorSucursal.Size = new System.Drawing.Size(520, 380);
            this.chartValorSucursal.ChartAreas.Add("ChartArea1");
            this.chartValorSucursal.Series.Add("Series1");
            this.chartValorSucursal.Series["Series1"].ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Column;
            this.chartValorSucursal.Titles.Add("Valor de Inventario por Sucursal");

            this.dgvCriticos.Location = new System.Drawing.Point(560, 260);
            this.dgvCriticos.Size = new System.Drawing.Size(520, 380);
            this.dgvCriticos.ReadOnly = true;
            this.dgvCriticos.AllowUserToAddRows = false;
            this.dgvCriticos.AllowUserToDeleteRows = false;
            this.dgvCriticos.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCriticos.BackgroundColor = System.Drawing.Color.White;
            this.dgvCriticos.RowHeadersVisible = false;
            this.dgvCriticos.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;

            this.colSucursal.DataPropertyName = "NombreSucursal";
            this.colSucursal.HeaderText = "Sucursal";

            this.colMaterial.DataPropertyName = "Material";
            this.colMaterial.HeaderText = "Material";

            this.colCantidad.DataPropertyName = "Cantidad";
            this.colCantidad.HeaderText = "Cant.";

            this.colStockMin.DataPropertyName = "StockMinimo";
            this.colStockMin.HeaderText = "Mínimo";

            this.colFalta.DataPropertyName = "Falta";
            this.colFalta.HeaderText = "Falta";

            this.dgvCriticos.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                this.colSucursal,
                this.colMaterial,
                this.colCantidad,
                this.colStockMin,
                this.colFalta
            });

            this.Controls.Add(this.dgvCriticos);
            this.Controls.Add(this.chartValorSucursal);
            this.Controls.Add(this.pnlKpiInv);
            this.Controls.Add(this.pnlTopInv);

            ((System.ComponentModel.ISupportInitialize)(this.pnlTopInv)).EndInit();
            this.pnlTopInv.ResumeLayout(false);
            this.pnlTopInv.PerformLayout();

            ((System.ComponentModel.ISupportInitialize)(this.pnlKpiInv)).EndInit();
            this.pnlKpiInv.ResumeLayout(false);
            this.pnlKpiInv.PerformLayout();

            ((System.ComponentModel.ISupportInitialize)(this.chartValorSucursal)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCriticos)).EndInit();

            this.ResumeLayout(false);
        }
    }
}
