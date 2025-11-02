namespace ProyectoPrograII
{
    partial class FrmVentas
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

        private Krypton.Toolkit.KryptonLabel lblCliente;
        private Krypton.Toolkit.KryptonComboBox cmbCliente;

        private Krypton.Toolkit.KryptonLabel lblSucursal;
        private Krypton.Toolkit.KryptonComboBox cmbSucursal;

        private Krypton.Toolkit.KryptonLabel lblFecha;
        private System.Windows.Forms.DateTimePicker dtpFechaVenta;

        private Krypton.Toolkit.KryptonLabel lblMetodo;
        private Krypton.Toolkit.KryptonComboBox cmbMetodoPago;

        private Krypton.Toolkit.KryptonLabel lblTotal;
        private Krypton.Toolkit.KryptonTextBox txtTotalVenta;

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

            this.lblCliente = new Krypton.Toolkit.KryptonLabel();
            this.cmbCliente = new Krypton.Toolkit.KryptonComboBox();

            this.lblSucursal = new Krypton.Toolkit.KryptonLabel();
            this.cmbSucursal = new Krypton.Toolkit.KryptonComboBox();

            this.lblFecha = new Krypton.Toolkit.KryptonLabel();
            this.dtpFechaVenta = new System.Windows.Forms.DateTimePicker();

            this.lblMetodo = new Krypton.Toolkit.KryptonLabel();
            this.cmbMetodoPago = new Krypton.Toolkit.KryptonComboBox();

            this.lblTotal = new Krypton.Toolkit.KryptonLabel();
            this.txtTotalVenta = new Krypton.Toolkit.KryptonTextBox();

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

            ((System.ComponentModel.ISupportInitialize)(this.cmbCliente)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbSucursal)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbMetodoPago)).BeginInit();

            this.Text = "Ventas";
            this.ClientSize = new System.Drawing.Size(1180, 700);

            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Height = 56;

            this.txtBuscar.Left = 12; this.txtBuscar.Top = 12; this.txtBuscar.Width = 260;
            this.btnRefrescar.Text = "Refrescar"; this.btnRefrescar.Left = 280; this.btnRefrescar.Top = 10; this.btnRefrescar.Width = 100;
            this.btnNuevo.Text = "Nuevo"; this.btnNuevo.Left = 388; this.btnNuevo.Top = 10; this.btnNuevo.Width = 90;

            this.panelTop.Controls.Add(this.txtBuscar);
            this.panelTop.Controls.Add(this.btnRefrescar);
            this.panelTop.Controls.Add(this.btnNuevo);
            var btnComprobanteVenta = new Krypton.Toolkit.KryptonButton();
            btnComprobanteVenta.Name = "btnComprobanteVenta";
            btnComprobanteVenta.Text = "Comprobante Venta (PDF)";
            btnComprobanteVenta.Width = 200;
            btnComprobanteVenta.Height = 32;

            btnComprobanteVenta.Left = 490;
            btnComprobanteVenta.Top = 10;

            btnComprobanteVenta.Click += btnComprobanteVenta_Click;

            this.panelTop.Controls.Add(btnComprobanteVenta);
            this.splitMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitMain.Orientation = System.Windows.Forms.Orientation.Vertical;
            this.splitMain.SplitterDistance = 730;

            this.dgv.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgv.ReadOnly = true;
            this.dgv.AllowUserToAddRows = false;
            this.dgv.AllowUserToDeleteRows = false;
            this.dgv.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgv.AutoGenerateColumns = false;

            this.dgv.Columns.Add(new System.Windows.Forms.DataGridViewTextBoxColumn { DataPropertyName = "IdVenta", HeaderText = "ID", Width = 60, Name = "IdVenta" });
            this.dgv.Columns.Add(new System.Windows.Forms.DataGridViewTextBoxColumn { DataPropertyName = "IdCliente", HeaderText = "IdCli", Width = 70, Name = "IdCliente" });
            this.dgv.Columns.Add(new System.Windows.Forms.DataGridViewTextBoxColumn { DataPropertyName = "Cliente", HeaderText = "Cliente", AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill, Name = "Cliente" });
            this.dgv.Columns.Add(new System.Windows.Forms.DataGridViewTextBoxColumn { DataPropertyName = "IdSucursal", HeaderText = "IdSuc", Width = 70, Name = "IdSucursal" });
            this.dgv.Columns.Add(new System.Windows.Forms.DataGridViewTextBoxColumn { DataPropertyName = "Sucursal", HeaderText = "Sucursal", Width = 160, Name = "Sucursal" });
            this.dgv.Columns.Add(new System.Windows.Forms.DataGridViewTextBoxColumn { DataPropertyName = "FechaVenta", HeaderText = "Fecha", Width = 110, Name = "FechaVenta" });
            this.dgv.Columns.Add(new System.Windows.Forms.DataGridViewTextBoxColumn { DataPropertyName = "TotalVenta", HeaderText = "Total", Width = 100, Name = "TotalVenta" });
            this.dgv.Columns.Add(new System.Windows.Forms.DataGridViewTextBoxColumn { DataPropertyName = "MetodoPago", HeaderText = "Método", Width = 110, Name = "MetodoPago" });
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
            this.cmbCliente.Width = 260;
            this.cmbSucursal.Width = 260;
            this.dtpFechaVenta.Width = 160; this.dtpFechaVenta.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.cmbMetodoPago.Width = 180;
            this.txtTotalVenta.Width = 160; this.txtTotalVenta.Text = "0.00";
            this.chkEstado.Text = "Activo";
            this.txtUsuarioAuditoria.Width = 220;
            this.dtpFechaAuditoria.Width = 200; this.dtpFechaAuditoria.Format = System.Windows.Forms.DateTimePickerFormat.Custom; this.dtpFechaAuditoria.CustomFormat = "yyyy-MM-dd HH:mm:ss";

            this.lblId.Text = "ID:";
            this.lblCliente.Text = "Cliente:";
            this.lblSucursal.Text = "Sucursal:";
            this.lblFecha.Text = "Fecha:";
            this.lblMetodo.Text = "Método Pago:";
            this.lblTotal.Text = "Total:";
            this.lblUsrAud.Text = "Usuario Auditoría:";
            this.lblFecAud.Text = "Fecha Auditoría:";

            this.tableEditor.Controls.Add(this.lblId, 0, this.tableEditor.RowCount);
            this.tableEditor.Controls.Add(this.txtId, 1, this.tableEditor.RowCount++);
            this.tableEditor.Controls.Add(this.lblCliente, 0, this.tableEditor.RowCount);
            this.tableEditor.Controls.Add(this.cmbCliente, 1, this.tableEditor.RowCount++);
            this.tableEditor.Controls.Add(this.lblSucursal, 0, this.tableEditor.RowCount);
            this.tableEditor.Controls.Add(this.cmbSucursal, 1, this.tableEditor.RowCount++);
            this.tableEditor.Controls.Add(this.lblFecha, 0, this.tableEditor.RowCount);
            this.tableEditor.Controls.Add(this.dtpFechaVenta, 1, this.tableEditor.RowCount++);
            this.tableEditor.Controls.Add(this.lblMetodo, 0, this.tableEditor.RowCount);
            this.tableEditor.Controls.Add(this.cmbMetodoPago, 1, this.tableEditor.RowCount++);
            this.tableEditor.Controls.Add(this.lblTotal, 0, this.tableEditor.RowCount);
            this.tableEditor.Controls.Add(this.txtTotalVenta, 1, this.tableEditor.RowCount++);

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
