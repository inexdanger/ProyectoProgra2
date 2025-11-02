using System.Windows.Forms;
using Krypton.Toolkit;

namespace ProyectoPrograII
{
    partial class FrmPagosClientes
    {
        private KryptonPanel panelTop;
        private KryptonTextBox txtBuscar;
        private KryptonButton btnRefrescar;
        private KryptonButton btnNuevo;

        private SplitContainer splitMain;
        private KryptonDataGridView dgv;

        private KryptonPanel editorWrapper;
        private TableLayoutPanel tableEditor;
        private FlowLayoutPanel flowActions;

        private KryptonLabel lblId;
        private KryptonTextBox txtId;

        private KryptonLabel lblVenta;
        private KryptonComboBox cmbVenta;

        private KryptonLabel lblFechaPago;
        private DateTimePicker dtpFechaPago;

        private KryptonLabel lblMonto;
        private KryptonTextBox txtMonto;

        private KryptonLabel lblMetodoPago;
        private KryptonComboBox cmbMetodoPago;

        private KryptonLabel lblReferencia;
        private KryptonTextBox txtReferencia;

        private KryptonCheckBox chkEstado;

        private KryptonLabel lblUsrAud;
        private KryptonTextBox txtUsuarioAuditoria;

        private KryptonLabel lblFecAud;
        private DateTimePicker dtpFechaAuditoria;

        private KryptonButton btnGuardar;
        private KryptonButton btnCancelar;
        private KryptonButton btnEliminar;

        private void InitializeComponent()
        {
            this.panelTop = new KryptonPanel();
            this.txtBuscar = new KryptonTextBox();
            this.btnRefrescar = new KryptonButton();
            this.btnNuevo = new KryptonButton();

            this.splitMain = new SplitContainer();
            this.dgv = new KryptonDataGridView();

            this.editorWrapper = new KryptonPanel();
            this.tableEditor = new TableLayoutPanel();
            this.flowActions = new FlowLayoutPanel();

            this.lblId = new KryptonLabel();
            this.txtId = new KryptonTextBox();

            this.lblVenta = new KryptonLabel();
            this.cmbVenta = new KryptonComboBox();

            this.lblFechaPago = new KryptonLabel();
            this.dtpFechaPago = new DateTimePicker();

            this.lblMonto = new KryptonLabel();
            this.txtMonto = new KryptonTextBox();

            this.lblMetodoPago = new KryptonLabel();
            this.cmbMetodoPago = new KryptonComboBox();

            this.lblReferencia = new KryptonLabel();
            this.txtReferencia = new KryptonTextBox();

            this.chkEstado = new KryptonCheckBox();

            this.lblUsrAud = new KryptonLabel();
            this.txtUsuarioAuditoria = new KryptonTextBox();

            this.lblFecAud = new KryptonLabel();
            this.dtpFechaAuditoria = new DateTimePicker();

            this.btnGuardar = new KryptonButton();
            this.btnCancelar = new KryptonButton();
            this.btnEliminar = new KryptonButton();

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
            ((System.ComponentModel.ISupportInitialize)(this.cmbMetodoPago)).BeginInit();

            this.Text = "Pagos de Clientes";
            this.ClientSize = new System.Drawing.Size(1150, 680);
            this.StartPosition = FormStartPosition.CenterScreen;

            this.panelTop.Dock = DockStyle.Top;
            this.panelTop.Height = 56;

            this.txtBuscar.Left = 12;
            this.txtBuscar.Top = 12;
            this.txtBuscar.Width = 260;

            this.btnRefrescar.Text = "Refrescar";
            this.btnRefrescar.Left = 280;
            this.btnRefrescar.Top = 10;
            this.btnRefrescar.Width = 100;

            this.btnNuevo.Text = "Nuevo";
            this.btnNuevo.Left = 388;
            this.btnNuevo.Top = 10;
            this.btnNuevo.Width = 90;

            this.panelTop.Controls.Add(this.txtBuscar);
            this.panelTop.Controls.Add(this.btnRefrescar);
            this.panelTop.Controls.Add(this.btnNuevo);

            this.splitMain.Dock = DockStyle.Fill;
            this.splitMain.Orientation = Orientation.Vertical;
            this.splitMain.SplitterDistance = 700;

            this.dgv.Dock = DockStyle.Fill;
            this.dgv.ReadOnly = true;
            this.dgv.AllowUserToAddRows = false;
            this.dgv.AllowUserToDeleteRows = false;
            this.dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgv.AutoGenerateColumns = false;

            this.dgv.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "IdPagoCliente", HeaderText = "ID", Width = 70, Name = "IdPagoCliente" });
            this.dgv.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "IdVenta", HeaderText = "IdVenta", Width = 80, Name = "IdVenta" });
            this.dgv.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "VentaDisplay", HeaderText = "Venta", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill, Name = "Venta" });
            this.dgv.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "FechaPago", HeaderText = "FechaPago", Width = 110, Name = "FechaPago", DefaultCellStyle = new DataGridViewCellStyle { Format = "yyyy-MM-dd" } });
            this.dgv.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Monto", HeaderText = "Monto", Width = 100, Name = "Monto", DefaultCellStyle = new DataGridViewCellStyle { Format = "N2", Alignment = DataGridViewContentAlignment.MiddleRight } });
            this.dgv.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "MetodoPago", HeaderText = "Método", Width = 110, Name = "MetodoPago" });
            this.dgv.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Referencia", HeaderText = "Referencia", Width = 140, Name = "Referencia" });
            this.dgv.Columns.Add(new DataGridViewCheckBoxColumn { DataPropertyName = "Estado", HeaderText = "Activo", Width = 60, Name = "Estado" });
            this.dgv.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "UsuarioAuditoria", HeaderText = "UsrAud", Width = 90, Name = "UsuarioAuditoria" });
            this.dgv.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "FechaAuditoria", HeaderText = "FecAud", Width = 140, Name = "FechaAuditoria", DefaultCellStyle = new DataGridViewCellStyle { Format = "yyyy-MM-dd HH:mm" } });

            this.splitMain.Panel1.Controls.Add(this.dgv);

            this.editorWrapper.Dock = DockStyle.Fill;
            this.editorWrapper.Padding = new Padding(16);

            this.tableEditor.ColumnCount = 2;
            this.tableEditor.RowCount = 0;
            this.tableEditor.Dock = DockStyle.Top;
            this.tableEditor.AutoSize = true;
            this.tableEditor.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            this.tableEditor.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            this.tableEditor.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));

            this.txtId.Width = 140; this.txtId.ReadOnly = true; this.txtId.Text = "0";
            this.cmbVenta.Width = 220;
            this.dtpFechaPago.Width = 160; this.dtpFechaPago.Format = DateTimePickerFormat.Short;
            this.txtMonto.Width = 160; this.txtMonto.Text = "0.00";
            this.cmbMetodoPago.Width = 180;
            this.txtReferencia.Width = 260;
            this.chkEstado.Text = "Activo";
            this.txtUsuarioAuditoria.Width = 220;
            this.dtpFechaAuditoria.Width = 200;
            this.dtpFechaAuditoria.Format = DateTimePickerFormat.Custom;
            this.dtpFechaAuditoria.CustomFormat = "yyyy-MM-dd HH:mm:ss";

            this.lblId.Text = "ID:";
            this.lblVenta.Text = "Venta:";
            this.lblFechaPago.Text = "Fecha Pago:";
            this.lblMonto.Text = "Monto:";
            this.lblMetodoPago.Text = "Método Pago:";
            this.lblReferencia.Text = "Referencia:";
            this.lblUsrAud.Text = "Usuario Auditoría:";
            this.lblFecAud.Text = "Fecha Auditoría:";

            this.tableEditor.Controls.Add(this.lblId, 0, this.tableEditor.RowCount);
            this.tableEditor.Controls.Add(this.txtId, 1, this.tableEditor.RowCount++);

            this.tableEditor.Controls.Add(this.lblVenta, 0, this.tableEditor.RowCount);
            this.tableEditor.Controls.Add(this.cmbVenta, 1, this.tableEditor.RowCount++);

            this.tableEditor.Controls.Add(this.lblFechaPago, 0, this.tableEditor.RowCount);
            this.tableEditor.Controls.Add(this.dtpFechaPago, 1, this.tableEditor.RowCount++);

            this.tableEditor.Controls.Add(this.lblMonto, 0, this.tableEditor.RowCount);
            this.tableEditor.Controls.Add(this.txtMonto, 1, this.tableEditor.RowCount++);

            this.tableEditor.Controls.Add(this.lblMetodoPago, 0, this.tableEditor.RowCount);
            this.tableEditor.Controls.Add(this.cmbMetodoPago, 1, this.tableEditor.RowCount++);

            this.tableEditor.Controls.Add(this.lblReferencia, 0, this.tableEditor.RowCount);
            this.tableEditor.Controls.Add(this.txtReferencia, 1, this.tableEditor.RowCount++);

            this.tableEditor.Controls.Add(new Label() { AutoSize = true, Width = 0, Height = 0 }, 0, this.tableEditor.RowCount);
            this.tableEditor.Controls.Add(this.chkEstado, 1, this.tableEditor.RowCount++);

            this.tableEditor.Controls.Add(this.lblUsrAud, 0, this.tableEditor.RowCount);
            this.tableEditor.Controls.Add(this.txtUsuarioAuditoria, 1, this.tableEditor.RowCount++);

            this.tableEditor.Controls.Add(this.lblFecAud, 0, this.tableEditor.RowCount);
            this.tableEditor.Controls.Add(this.dtpFechaAuditoria, 1, this.tableEditor.RowCount++);

            this.flowActions.Dock = DockStyle.Bottom;
            this.flowActions.Height = 56;
            this.flowActions.FlowDirection = FlowDirection.RightToLeft;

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
