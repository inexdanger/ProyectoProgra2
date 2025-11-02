using System.Windows.Forms;
using Krypton.Toolkit;

namespace ProyectoPrograII
{
    partial class FrmEmpleados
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

        private KryptonLabel lblNombres;
        private KryptonTextBox txtNombres;

        private KryptonLabel lblTelefono;
        private KryptonTextBox txtTelefono;

        private KryptonLabel lblCorreo;
        private KryptonTextBox txtCorreo;

        private KryptonLabel lblCargo;
        private KryptonTextBox txtCargo;

        private KryptonLabel lblSalarioBase;
        private KryptonTextBox txtSalarioBase;

        private KryptonLabel lblFechaIngreso;
        private DateTimePicker dtpFechaIngreso;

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

            this.lblNombres = new KryptonLabel();
            this.txtNombres = new KryptonTextBox();

            this.lblTelefono = new KryptonLabel();
            this.txtTelefono = new KryptonTextBox();

            this.lblCorreo = new KryptonLabel();
            this.txtCorreo = new KryptonTextBox();

            this.lblCargo = new KryptonLabel();
            this.txtCargo = new KryptonTextBox();

            this.lblSalarioBase = new KryptonLabel();
            this.txtSalarioBase = new KryptonTextBox();

            this.lblFechaIngreso = new KryptonLabel();
            this.dtpFechaIngreso = new DateTimePicker();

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

            this.Text = "Empleados";
            this.ClientSize = new System.Drawing.Size(1100, 650);
            this.StartPosition = FormStartPosition.CenterScreen;

            this.panelTop.Dock = DockStyle.Top;
            this.panelTop.Height = 56;
            this.txtBuscar.Left = 12; this.txtBuscar.Top = 12; this.txtBuscar.Width = 260;
            this.btnRefrescar.Text = "Refrescar"; this.btnRefrescar.Left = 280; this.btnRefrescar.Top = 10; this.btnRefrescar.Width = 100;
            this.btnNuevo.Text = "Nuevo"; this.btnNuevo.Left = 388; this.btnNuevo.Top = 10; this.btnNuevo.Width = 90;
            this.panelTop.Controls.Add(this.txtBuscar);
            this.panelTop.Controls.Add(this.btnRefrescar);
            this.panelTop.Controls.Add(this.btnNuevo);

            this.splitMain.Dock = DockStyle.Fill;
            this.splitMain.Orientation = Orientation.Vertical;
            this.splitMain.SplitterDistance = 650;

            this.dgv.Dock = DockStyle.Fill;
            this.dgv.ReadOnly = true;
            this.dgv.AllowUserToAddRows = false;
            this.dgv.AllowUserToDeleteRows = false;
            this.dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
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

            this.txtId.Width = 100; this.txtId.ReadOnly = true; this.txtId.Text = "0";
            this.txtNombres.Width = 260;
            this.txtTelefono.Width = 200;
            this.txtCorreo.Width = 260;
            this.txtCargo.Width = 220;
            this.txtSalarioBase.Width = 120;
            this.txtUsuarioAuditoria.Width = 200;
            this.dtpFechaIngreso.Width = 160;
            this.dtpFechaIngreso.Format = DateTimePickerFormat.Short;
            this.dtpFechaAuditoria.Width = 200;
            this.dtpFechaAuditoria.Format = DateTimePickerFormat.Custom;
            this.dtpFechaAuditoria.CustomFormat = "yyyy-MM-dd HH:mm:ss";

            this.lblId.Text = "ID:";
            this.lblNombres.Text = "Nombres:";
            this.lblTelefono.Text = "Teléfono:";
            this.lblCorreo.Text = "Correo:";
            this.lblCargo.Text = "Cargo:";
            this.lblSalarioBase.Text = "Salario Base:";
            this.lblFechaIngreso.Text = "Fecha Ingreso:";
            this.chkEstado.Text = "Activo";
            this.lblUsrAud.Text = "Usuario Auditoría:";
            this.lblFecAud.Text = "Fecha Auditoría:";

            this.tableEditor.Controls.Add(this.lblId, 0, this.tableEditor.RowCount);
            this.tableEditor.Controls.Add(this.txtId, 1, this.tableEditor.RowCount++);
            this.tableEditor.Controls.Add(this.lblNombres, 0, this.tableEditor.RowCount);
            this.tableEditor.Controls.Add(this.txtNombres, 1, this.tableEditor.RowCount++);
            this.tableEditor.Controls.Add(this.lblTelefono, 0, this.tableEditor.RowCount);
            this.tableEditor.Controls.Add(this.txtTelefono, 1, this.tableEditor.RowCount++);
            this.tableEditor.Controls.Add(this.lblCorreo, 0, this.tableEditor.RowCount);
            this.tableEditor.Controls.Add(this.txtCorreo, 1, this.tableEditor.RowCount++);
            this.tableEditor.Controls.Add(this.lblCargo, 0, this.tableEditor.RowCount);
            this.tableEditor.Controls.Add(this.txtCargo, 1, this.tableEditor.RowCount++);
            this.tableEditor.Controls.Add(this.lblSalarioBase, 0, this.tableEditor.RowCount);
            this.tableEditor.Controls.Add(this.txtSalarioBase, 1, this.tableEditor.RowCount++);
            this.tableEditor.Controls.Add(this.lblFechaIngreso, 0, this.tableEditor.RowCount);
            this.tableEditor.Controls.Add(this.dtpFechaIngreso, 1, this.tableEditor.RowCount++);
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
