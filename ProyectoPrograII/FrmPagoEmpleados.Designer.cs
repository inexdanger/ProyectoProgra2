using System.Windows.Forms;
using Krypton.Toolkit;

namespace ProyectoPrograII
{
    partial class FrmPagoEmpleados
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

        private KryptonLabel lblEmpleado;
        private KryptonComboBox cmbEmpleado;

        private KryptonLabel lblSueldoBase;
        private KryptonTextBox txtSueldoBase;

        private KryptonLabel lblHorasExtras;
        private KryptonTextBox txtHorasExtras;

        private KryptonLabel lblBonificacion;
        private KryptonTextBox txtBonificacion;

        private KryptonLabel lblDescuento;
        private KryptonTextBox txtDescuento;

        private KryptonLabel lblTotalPago;
        private KryptonTextBox txtTotalPago;

        private KryptonLabel lblFechaPago;
        private DateTimePicker dtpFechaPago;

        private KryptonLabel lblMetodoPago;
        private KryptonComboBox cmbMetodoPago;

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

            this.lblEmpleado = new KryptonLabel();
            this.cmbEmpleado = new KryptonComboBox();

            this.lblSueldoBase = new KryptonLabel();
            this.txtSueldoBase = new KryptonTextBox();

            this.lblHorasExtras = new KryptonLabel();
            this.txtHorasExtras = new KryptonTextBox();

            this.lblBonificacion = new KryptonLabel();
            this.txtBonificacion = new KryptonTextBox();

            this.lblDescuento = new KryptonLabel();
            this.txtDescuento = new KryptonTextBox();

            this.lblTotalPago = new KryptonLabel();
            this.txtTotalPago = new KryptonTextBox();

            this.lblFechaPago = new KryptonLabel();
            this.dtpFechaPago = new DateTimePicker();

            this.lblMetodoPago = new KryptonLabel();
            this.cmbMetodoPago = new KryptonComboBox();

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

            ((System.ComponentModel.ISupportInitialize)(this.cmbEmpleado)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbMetodoPago)).BeginInit();

            this.Text = "Pagos a Empleados";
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
            var btnRecibo = new KryptonButton();
            btnRecibo.Text = "Recibo (PDF)";
            btnRecibo.Width = 130;
            btnRecibo.Height = 32;
            btnRecibo.Left = 490; 
            btnRecibo.Top = 10;

            btnRecibo.Click += btnReciboPagoEmpleado_Click;

            this.panelTop.Controls.Add(btnRecibo);
            this.splitMain.Dock = DockStyle.Fill;
            this.splitMain.Orientation = Orientation.Vertical;
            this.splitMain.SplitterDistance = 700;

            this.dgv.Dock = DockStyle.Fill;
            this.dgv.ReadOnly = true;
            this.dgv.AllowUserToAddRows = false;
            this.dgv.AllowUserToDeleteRows = false;
            this.dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgv.AutoGenerateColumns = false;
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

            this.txtId.Width = 120; this.txtId.ReadOnly = true; this.txtId.Text = "0";

            this.cmbEmpleado.Width = 220;
            this.cmbEmpleado.DropDownStyle = ComboBoxStyle.DropDownList;

            this.txtSueldoBase.Width = 140; this.txtSueldoBase.Text = "0.00";
            this.txtHorasExtras.Width = 100; this.txtHorasExtras.Text = "0";
            this.txtBonificacion.Width = 140; this.txtBonificacion.Text = "0.00";
            this.txtDescuento.Width = 140; this.txtDescuento.Text = "0.00";
            this.txtTotalPago.Width = 140; this.txtTotalPago.ReadOnly = true; this.txtTotalPago.Text = "0.00";

            this.dtpFechaPago.Width = 180;
            this.dtpFechaPago.Format = DateTimePickerFormat.Custom;
            this.dtpFechaPago.CustomFormat = "yyyy-MM-dd";

            this.cmbMetodoPago.Width = 180;
            this.cmbMetodoPago.DropDownStyle = ComboBoxStyle.DropDownList;

            this.chkEstado.Text = "Activo";

            this.txtUsuarioAuditoria.Width = 200;
            this.txtUsuarioAuditoria.ReadOnly = true;

            this.dtpFechaAuditoria.Width = 200;
            this.dtpFechaAuditoria.Format = DateTimePickerFormat.Custom;
            this.dtpFechaAuditoria.CustomFormat = "yyyy-MM-dd HH:mm:ss";
            this.dtpFechaAuditoria.Enabled = false;

            this.lblId.Text = "ID:";
            this.lblEmpleado.Text = "Empleado:";
            this.lblSueldoBase.Text = "Sueldo Base:";
            this.lblHorasExtras.Text = "Horas Extras:";
            this.lblBonificacion.Text = "Bonificación:";
            this.lblDescuento.Text = "Descuento:";
            this.lblTotalPago.Text = "Total Pago:";
            this.lblFechaPago.Text = "Fecha Pago:";
            this.lblMetodoPago.Text = "Método Pago:";
            this.lblUsrAud.Text = "Usuario Auditoría:";
            this.lblFecAud.Text = "Fecha Auditoría:";

            this.tableEditor.Controls.Add(this.lblId, 0, this.tableEditor.RowCount);
            this.tableEditor.Controls.Add(this.txtId, 1, this.tableEditor.RowCount++);

            this.tableEditor.Controls.Add(this.lblEmpleado, 0, this.tableEditor.RowCount);
            this.tableEditor.Controls.Add(this.cmbEmpleado, 1, this.tableEditor.RowCount++);

            this.tableEditor.Controls.Add(this.lblSueldoBase, 0, this.tableEditor.RowCount);
            this.tableEditor.Controls.Add(this.txtSueldoBase, 1, this.tableEditor.RowCount++);

            this.tableEditor.Controls.Add(this.lblHorasExtras, 0, this.tableEditor.RowCount);
            this.tableEditor.Controls.Add(this.txtHorasExtras, 1, this.tableEditor.RowCount++);

            this.tableEditor.Controls.Add(this.lblBonificacion, 0, this.tableEditor.RowCount);
            this.tableEditor.Controls.Add(this.txtBonificacion, 1, this.tableEditor.RowCount++);

            this.tableEditor.Controls.Add(this.lblDescuento, 0, this.tableEditor.RowCount);
            this.tableEditor.Controls.Add(this.txtDescuento, 1, this.tableEditor.RowCount++);

            this.tableEditor.Controls.Add(this.lblTotalPago, 0, this.tableEditor.RowCount);
            this.tableEditor.Controls.Add(this.txtTotalPago, 1, this.tableEditor.RowCount++);

            this.tableEditor.Controls.Add(this.lblFechaPago, 0, this.tableEditor.RowCount);
            this.tableEditor.Controls.Add(this.dtpFechaPago, 1, this.tableEditor.RowCount++);

            this.tableEditor.Controls.Add(this.lblMetodoPago, 0, this.tableEditor.RowCount);
            this.tableEditor.Controls.Add(this.cmbMetodoPago, 1, this.tableEditor.RowCount++);

            this.tableEditor.Controls.Add(new Label() { AutoSize = true, Width = 0, Height = 0 }, 0, this.tableEditor.RowCount);
            this.tableEditor.Controls.Add(this.chkEstado, 1, this.tableEditor.RowCount++);

            this.tableEditor.Controls.Add(this.lblUsrAud, 0, this.tableEditor.RowCount);
            this.tableEditor.Controls.Add(this.txtUsuarioAuditoria, 1, this.tableEditor.RowCount++);

            this.tableEditor.Controls.Add(this.lblFecAud, 0, this.tableEditor.RowCount);
            this.tableEditor.Controls.Add(this.dtpFechaAuditoria, 1, this.tableEditor.RowCount++);

            this.flowActions.Dock = DockStyle.Bottom;
            this.flowActions.Height = 56;
            this.flowActions.FlowDirection = FlowDirection.RightToLeft;

            this.btnGuardar.Text = "Guardar";
            this.btnGuardar.Width = 110;

            this.btnCancelar.Text = "Cancelar";
            this.btnCancelar.Width = 110;

            this.btnEliminar.Text = "Eliminar";
            this.btnEliminar.Width = 110;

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
