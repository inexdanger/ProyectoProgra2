namespace ProyectoPrograII
{
    partial class FrmDetalleVentas
    {
        private Krypton.Toolkit.KryptonPanel panelTop;
        private Krypton.Toolkit.KryptonTextBox txtBuscar;
        private Krypton.Toolkit.KryptonButton btnRefrescar;
        private Krypton.Toolkit.KryptonButton btnNuevo;

        private System.Windows.Forms.SplitContainer splitMain;
        private Krypton.Toolkit.KryptonDataGridView dgv;

        private Krypton.Toolkit.KryptonPanel editorWrapper;
        private System.Windows.Forms.TableLayoutPanel tableEditor;
        private System.Windows.Forms.FlowLayoutPanel flowActions;

        private Krypton.Toolkit.KryptonLabel lblId;
        private Krypton.Toolkit.KryptonTextBox txtId;

        private Krypton.Toolkit.KryptonLabel lblVenta;
        private Krypton.Toolkit.KryptonComboBox cmbVenta;

        private Krypton.Toolkit.KryptonLabel lblMaterial;
        private Krypton.Toolkit.KryptonComboBox cmbMaterial;

        private Krypton.Toolkit.KryptonLabel lblCantidad;
        private Krypton.Toolkit.KryptonTextBox txtCantidad;

        private Krypton.Toolkit.KryptonLabel lblPrecio;
        private Krypton.Toolkit.KryptonTextBox txtPrecioUnitario;

        private Krypton.Toolkit.KryptonLabel lblDescPct;
        private Krypton.Toolkit.KryptonComboBox cmbDescuento;

        private Krypton.Toolkit.KryptonLabel lblDescuento;
        private Krypton.Toolkit.KryptonTextBox txtDescuento;

        private Krypton.Toolkit.KryptonLabel lblImpuesto;
        private Krypton.Toolkit.KryptonTextBox txtImpuesto;

        private Krypton.Toolkit.KryptonLabel lblTotal;
        private Krypton.Toolkit.KryptonTextBox txtTotal;

        private Krypton.Toolkit.KryptonCheckBox chkEstado;

        private Krypton.Toolkit.KryptonLabel lblUsrAud;
        private Krypton.Toolkit.KryptonTextBox txtUsuarioAuditoria;

        private Krypton.Toolkit.KryptonLabel lblFecAud;
        private System.Windows.Forms.DateTimePicker dtpFechaAuditoria;

        private Krypton.Toolkit.KryptonButton btnGuardar;
        private Krypton.Toolkit.KryptonButton btnCancelar;
        private Krypton.Toolkit.KryptonButton btnEliminar;

        private void InitializeComponent()
        {
            this.panelTop = new Krypton.Toolkit.KryptonPanel();
            this.txtBuscar = new Krypton.Toolkit.KryptonTextBox();
            this.btnRefrescar = new Krypton.Toolkit.KryptonButton();
            this.btnNuevo = new Krypton.Toolkit.KryptonButton();

            this.splitMain = new System.Windows.Forms.SplitContainer();
            this.dgv = new Krypton.Toolkit.KryptonDataGridView();

            this.editorWrapper = new Krypton.Toolkit.KryptonPanel();
            this.tableEditor = new System.Windows.Forms.TableLayoutPanel();
            this.flowActions = new System.Windows.Forms.FlowLayoutPanel();

            this.lblId = new Krypton.Toolkit.KryptonLabel();
            this.txtId = new Krypton.Toolkit.KryptonTextBox();

            this.lblVenta = new Krypton.Toolkit.KryptonLabel();
            this.cmbVenta = new Krypton.Toolkit.KryptonComboBox();

            this.lblMaterial = new Krypton.Toolkit.KryptonLabel();
            this.cmbMaterial = new Krypton.Toolkit.KryptonComboBox();

            this.lblCantidad = new Krypton.Toolkit.KryptonLabel();
            this.txtCantidad = new Krypton.Toolkit.KryptonTextBox();

            this.lblPrecio = new Krypton.Toolkit.KryptonLabel();
            this.txtPrecioUnitario = new Krypton.Toolkit.KryptonTextBox();

            this.lblDescPct = new Krypton.Toolkit.KryptonLabel();
            this.cmbDescuento = new Krypton.Toolkit.KryptonComboBox();

            this.lblDescuento = new Krypton.Toolkit.KryptonLabel();
            this.txtDescuento = new Krypton.Toolkit.KryptonTextBox();

            this.lblImpuesto = new Krypton.Toolkit.KryptonLabel();
            this.txtImpuesto = new Krypton.Toolkit.KryptonTextBox();

            this.lblTotal = new Krypton.Toolkit.KryptonLabel();
            this.txtTotal = new Krypton.Toolkit.KryptonTextBox();

            this.chkEstado = new Krypton.Toolkit.KryptonCheckBox();

            this.lblUsrAud = new Krypton.Toolkit.KryptonLabel();
            this.txtUsuarioAuditoria = new Krypton.Toolkit.KryptonTextBox();

            this.lblFecAud = new Krypton.Toolkit.KryptonLabel();
            this.dtpFechaAuditoria = new System.Windows.Forms.DateTimePicker();

            this.btnGuardar = new Krypton.Toolkit.KryptonButton();
            this.btnCancelar = new Krypton.Toolkit.KryptonButton();
            this.btnEliminar = new Krypton.Toolkit.KryptonButton();

            ((System.ComponentModel.ISupportInitialize)(this.panelTop)).BeginInit();
            this.panelTop.SuspendLayout();

            ((System.ComponentModel.ISupportInitialize)(this.splitMain)).BeginInit();
            this.splitMain.Panel1.SuspendLayout();
            this.splitMain.Panel2.SuspendLayout();
            this.splitMain.SuspendLayout();

            ((System.ComponentModel.ISupportInitialize)(this.dgv)).BeginInit();

            ((System.ComponentModel.ISupportInitialize)(this.editorWrapper)).BeginInit();
            this.editorWrapper.SuspendLayout();

            ((System.ComponentModel.ISupportInitialize)(this.cmbVenta)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbMaterial)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbDescuento)).BeginInit();

            this.Text = "Detalle de Ventas";
            this.ClientSize = new System.Drawing.Size(1200, 720);

            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Height = 56;

            this.txtBuscar.Left = 12; this.txtBuscar.Top = 12; this.txtBuscar.Width = 260;
            this.btnRefrescar.Text = "Refrescar"; this.btnRefrescar.Left = 280; this.btnRefrescar.Top = 10; this.btnRefrescar.Width = 100;
            this.btnNuevo.Text = "Nuevo"; this.btnNuevo.Left = 388; this.btnNuevo.Top = 10; this.btnNuevo.Width = 90;

            this.panelTop.Controls.Add(this.txtBuscar);
            this.panelTop.Controls.Add(this.btnRefrescar);
            this.panelTop.Controls.Add(this.btnNuevo);

            this.splitMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitMain.Orientation = System.Windows.Forms.Orientation.Vertical;
            this.splitMain.SplitterDistance = 760;

            this.dgv.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgv.ReadOnly = true;
            this.dgv.AllowUserToAddRows = false;
            this.dgv.AllowUserToDeleteRows = false;
            this.dgv.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgv.AutoGenerateColumns = false;

            this.dgv.Columns.Add(new System.Windows.Forms.DataGridViewTextBoxColumn { DataPropertyName = "IdDetalleVenta", HeaderText = "ID", Width = 60, Name = "IdDetalleVenta" });
            this.dgv.Columns.Add(new System.Windows.Forms.DataGridViewTextBoxColumn { DataPropertyName = "IdVenta", HeaderText = "IdVenta", Width = 80, Name = "IdVenta" });
            this.dgv.Columns.Add(new System.Windows.Forms.DataGridViewTextBoxColumn { DataPropertyName = "Venta", HeaderText = "Venta", Width = 120, Name = "Venta" });
            this.dgv.Columns.Add(new System.Windows.Forms.DataGridViewTextBoxColumn { DataPropertyName = "IdMaterial", HeaderText = "IdMat", Width = 70, Name = "IdMaterial" });
            this.dgv.Columns.Add(new System.Windows.Forms.DataGridViewTextBoxColumn { DataPropertyName = "Material", HeaderText = "Material", AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill, Name = "Material" });
            this.dgv.Columns.Add(new System.Windows.Forms.DataGridViewTextBoxColumn { DataPropertyName = "Cantidad", HeaderText = "Cant.", Width = 70, Name = "Cantidad" });
            this.dgv.Columns.Add(new System.Windows.Forms.DataGridViewTextBoxColumn { DataPropertyName = "PrecioUnitario", HeaderText = "Precio", Width = 90, Name = "PrecioUnitario" });
            this.dgv.Columns.Add(new System.Windows.Forms.DataGridViewTextBoxColumn { DataPropertyName = "Descuento", HeaderText = "Desc.", Width = 90, Name = "Descuento" });
            this.dgv.Columns.Add(new System.Windows.Forms.DataGridViewTextBoxColumn { DataPropertyName = "Impuesto", HeaderText = "IVA 12%", Width = 90, Name = "Impuesto" });
            this.dgv.Columns.Add(new System.Windows.Forms.DataGridViewTextBoxColumn { DataPropertyName = "Total", HeaderText = "Total", Width = 100, Name = "Total" });
            this.dgv.Columns.Add(new System.Windows.Forms.DataGridViewCheckBoxColumn { DataPropertyName = "Estado", HeaderText = "Activo", Width = 60, Name = "Estado" });
            this.dgv.Columns.Add(new System.Windows.Forms.DataGridViewTextBoxColumn { DataPropertyName = "UsuarioAuditoria", HeaderText = "UsrAud", Width = 90, Name = "UsuarioAuditoria" });
            this.dgv.Columns.Add(new System.Windows.Forms.DataGridViewTextBoxColumn { DataPropertyName = "FechaAuditoria", HeaderText = "FecAud", Width = 130, Name = "FechaAuditoria" });

            this.splitMain.Panel1.Controls.Add(this.dgv);

            this.editorWrapper.Dock = System.Windows.Forms.DockStyle.Fill;
            this.editorWrapper.Padding = new System.Windows.Forms.Padding(16);

            this.tableEditor.ColumnCount = 2;
            this.tableEditor.RowCount = 0;
            this.tableEditor.Dock = System.Windows.Forms.DockStyle.Top;
            this.tableEditor.AutoSize = true;
            this.tableEditor.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.tableEditor.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tableEditor.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));

            this.txtId.Width = 120; this.txtId.ReadOnly = true; this.txtId.Text = "0";
            this.cmbVenta.Width = 200;
            this.cmbMaterial.Width = 220;
            this.txtCantidad.Width = 120; this.txtCantidad.Text = "1";
            this.txtPrecioUnitario.Width = 120; this.txtPrecioUnitario.Text = "0.00";
            this.cmbDescuento.Width = 120;
            this.txtDescuento.Width = 120; this.txtDescuento.ReadOnly = true; this.txtDescuento.Text = "0.00";
            this.txtImpuesto.Width = 120; this.txtImpuesto.ReadOnly = true; this.txtImpuesto.Text = "0.00";
            this.txtTotal.Width = 140; this.txtTotal.ReadOnly = true; this.txtTotal.Text = "0.00";
            this.chkEstado.Text = "Activo";
            this.txtUsuarioAuditoria.Width = 220;
            this.dtpFechaAuditoria.Width = 200; this.dtpFechaAuditoria.Format = System.Windows.Forms.DateTimePickerFormat.Custom; this.dtpFechaAuditoria.CustomFormat = "yyyy-MM-dd HH:mm:ss";

            this.lblId.Text = "ID:";
            this.lblVenta.Text = "Venta:";
            this.lblMaterial.Text = "Material:";
            this.lblCantidad.Text = "Cantidad:";
            this.lblPrecio.Text = "Precio Unitario:";
            this.lblDescPct.Text = "Descuento %:";
            this.lblDescuento.Text = "Descuento:";
            this.lblImpuesto.Text = "Impuesto (12%):";
            this.lblTotal.Text = "Total:";
            this.lblUsrAud.Text = "Usuario Auditoría:";
            this.lblFecAud.Text = "Fecha Auditoría:";

            this.tableEditor.Controls.Add(this.lblId, 0, this.tableEditor.RowCount);
            this.tableEditor.Controls.Add(this.txtId, 1, this.tableEditor.RowCount++);
            this.tableEditor.Controls.Add(this.lblVenta, 0, this.tableEditor.RowCount);
            this.tableEditor.Controls.Add(this.cmbVenta, 1, this.tableEditor.RowCount++);
            this.tableEditor.Controls.Add(this.lblMaterial, 0, this.tableEditor.RowCount);
            this.tableEditor.Controls.Add(this.cmbMaterial, 1, this.tableEditor.RowCount++);
            this.tableEditor.Controls.Add(this.lblCantidad, 0, this.tableEditor.RowCount);
            this.tableEditor.Controls.Add(this.txtCantidad, 1, this.tableEditor.RowCount++);
            this.tableEditor.Controls.Add(this.lblPrecio, 0, this.tableEditor.RowCount);
            this.tableEditor.Controls.Add(this.txtPrecioUnitario, 1, this.tableEditor.RowCount++);
            this.tableEditor.Controls.Add(this.lblDescPct, 0, this.tableEditor.RowCount);
            this.tableEditor.Controls.Add(this.cmbDescuento, 1, this.tableEditor.RowCount++);
            this.tableEditor.Controls.Add(this.lblDescuento, 0, this.tableEditor.RowCount);
            this.tableEditor.Controls.Add(this.txtDescuento, 1, this.tableEditor.RowCount++);
            this.tableEditor.Controls.Add(this.lblImpuesto, 0, this.tableEditor.RowCount);
            this.tableEditor.Controls.Add(this.txtImpuesto, 1, this.tableEditor.RowCount++);
            this.tableEditor.Controls.Add(this.lblTotal, 0, this.tableEditor.RowCount);
            this.tableEditor.Controls.Add(this.txtTotal, 1, this.tableEditor.RowCount++);

            this.tableEditor.Controls.Add(new System.Windows.Forms.Label() { AutoSize = true, Width = 0, Height = 0 }, 0, this.tableEditor.RowCount);
            this.tableEditor.Controls.Add(this.chkEstado, 1, this.tableEditor.RowCount++);

            this.tableEditor.Controls.Add(this.lblUsrAud, 0, this.tableEditor.RowCount);
            this.tableEditor.Controls.Add(this.txtUsuarioAuditoria, 1, this.tableEditor.RowCount++);
            this.tableEditor.Controls.Add(this.lblFecAud, 0, this.tableEditor.RowCount);
            this.tableEditor.Controls.Add(this.dtpFechaAuditoria, 1, this.tableEditor.RowCount++);

            this.flowActions.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.flowActions.Height = 56;
            this.flowActions.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;

            this.btnGuardar.Text = "Guardar"; this.btnGuardar.Width = 110;
            this.btnCancelar.Text = "Cancelar"; this.btnCancelar.Width = 110;
            this.btnEliminar.Text = "Eliminar"; this.btnEliminar.Width = 110;

            this.flowActions.Controls.Add(this.btnGuardar);
            this.flowActions.Controls.Add(this.btnCancelar);
            this.flowActions.Controls.Add(this.btnEliminar);

            this.editorWrapper.Controls.Add(this.tableEditor);
            this.editorWrapper.Controls.Add(this.flowActions);
            this.splitMain.Panel2.Controls.Add(this.editorWrapper);

            this.Controls.Add(this.splitMain);
            this.Controls.Add(this.panelTop);

            ((System.ComponentModel.ISupportInitialize)(this.editorWrapper)).EndInit();
            this.editorWrapper.ResumeLayout(false);
            this.editorWrapper.PerformLayout();

            ((System.ComponentModel.ISupportInitialize)(this.dgv)).EndInit();

            this.splitMain.Panel1.ResumeLayout(false);
            this.splitMain.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitMain)).EndInit();
            this.splitMain.ResumeLayout(false);

            this.panelTop.ResumeLayout(false);
            this.panelTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.panelTop)).EndInit();
        }
    }
}
