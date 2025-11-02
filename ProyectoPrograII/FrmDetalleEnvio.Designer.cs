using System.Windows.Forms;
using Krypton.Toolkit;

namespace ProyectoPrograII
{
    partial class FrmDetalleEnvio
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

        private KryptonLabel lblIdEnvio;
        private KryptonComboBox cboIdEnvio;

        private KryptonLabel lblIdMaterial;
        private KryptonComboBox cboIdMaterial;

        private KryptonLabel lblCantidad;
        private KryptonTextBox txtCantidad;

        private KryptonLabel lblCostoUnitario;
        private KryptonTextBox txtCostoUnitario;

        private KryptonLabel lblCostoTotal;
        private KryptonTextBox txtCostoTotal;

        private KryptonCheckBox chkEstado;

        private KryptonLabel lblUsrAud;
        private KryptonTextBox txtUsuarioAuditoria;

        private KryptonLabel lblFecAud;
        private DateTimePicker dtpFechaAuditoria;

        private KryptonButton btnGuardar;
        private KryptonButton btnCancelar;
        private KryptonButton btnEliminar;

        private System.ComponentModel.IContainer components = null;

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

            this.lblIdEnvio = new KryptonLabel();
            this.cboIdEnvio = new KryptonComboBox();

            this.lblIdMaterial = new KryptonLabel();
            this.cboIdMaterial = new KryptonComboBox();

            this.lblCantidad = new KryptonLabel();
            this.txtCantidad = new KryptonTextBox();

            this.lblCostoUnitario = new KryptonLabel();
            this.txtCostoUnitario = new KryptonTextBox();

            this.lblCostoTotal = new KryptonLabel();
            this.txtCostoTotal = new KryptonTextBox();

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

            ((System.ComponentModel.ISupportInitialize)(this.cboIdEnvio)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cboIdMaterial)).BeginInit();

            this.SuspendLayout();

            this.components = new System.ComponentModel.Container();
            this.Text = "Detalle de Envío";
            this.ClientSize = new System.Drawing.Size(1100, 650);
            this.StartPosition = FormStartPosition.CenterScreen;

            this.panelTop.Dock = DockStyle.Top;
            this.panelTop.Height = 56;

            this.txtBuscar.Left = 12;
            this.txtBuscar.Top = 12;
            this.txtBuscar.Width = 260;
            this.txtBuscar.Name = "txtBuscar";
 
            this.btnRefrescar.Left = 280;
            this.btnRefrescar.Top = 10;
            this.btnRefrescar.Width = 100;
            this.btnRefrescar.Name = "btnRefrescar";
            this.btnRefrescar.Text = "Refrescar";

            this.btnNuevo.Left = 388;
            this.btnNuevo.Top = 10;
            this.btnNuevo.Width = 90;
            this.btnNuevo.Name = "btnNuevo";
            this.btnNuevo.Text = "Nuevo";

            this.panelTop.Controls.Add(this.txtBuscar);
            this.panelTop.Controls.Add(this.btnRefrescar);
            this.panelTop.Controls.Add(this.btnNuevo);

            this.splitMain.Dock = DockStyle.Fill;
            this.splitMain.Orientation = Orientation.Vertical;
            this.splitMain.SplitterDistance = 650;
            this.splitMain.Name = "splitMain";

            this.dgv.Dock = DockStyle.Fill;
            this.dgv.ReadOnly = true;
            this.dgv.AllowUserToAddRows = false;
            this.dgv.AllowUserToDeleteRows = false;
            this.dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgv.MultiSelect = false;
            this.dgv.Name = "dgv";

            this.splitMain.Panel1.Controls.Add(this.dgv);

            this.editorWrapper.Dock = DockStyle.Fill;
            this.editorWrapper.Padding = new Padding(16);
            this.editorWrapper.Name = "editorWrapper";

            this.tableEditor.ColumnCount = 2;
            this.tableEditor.RowCount = 0;
            this.tableEditor.Dock = DockStyle.Top;
            this.tableEditor.AutoSize = true;
            this.tableEditor.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            this.tableEditor.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            this.tableEditor.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            this.tableEditor.Name = "tableEditor";

            this.txtId.Width = 120;
            this.txtId.ReadOnly = true;
            this.txtId.Text = "0";
            this.txtId.Name = "txtId";

            this.cboIdEnvio.Width = 200;
            this.cboIdEnvio.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cboIdEnvio.Name = "cboIdEnvio";

            this.cboIdMaterial.Width = 200;
            this.cboIdMaterial.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cboIdMaterial.Name = "cboIdMaterial";

            this.txtCantidad.Width = 120;
            this.txtCantidad.Text = "0";
            this.txtCantidad.Name = "txtCantidad";

            this.txtCostoUnitario.Width = 120;
            this.txtCostoUnitario.Text = "0.00";
            this.txtCostoUnitario.Name = "txtCostoUnitario";

            this.txtCostoTotal.Width = 120;
            this.txtCostoTotal.Text = "0.00";
            this.txtCostoTotal.Name = "txtCostoTotal";
            this.txtCostoTotal.ReadOnly = true;
            this.txtCostoTotal.Enabled = false;

            this.chkEstado.Text = "Activo";
            this.chkEstado.Checked = true;
            this.chkEstado.Name = "chkEstado";

            this.txtUsuarioAuditoria.Width = 200;
            this.txtUsuarioAuditoria.Name = "txtUsuarioAuditoria";

            this.dtpFechaAuditoria.Width = 200;
            this.dtpFechaAuditoria.Format = DateTimePickerFormat.Custom;
            this.dtpFechaAuditoria.CustomFormat = "yyyy-MM-dd HH:mm:ss";
            this.dtpFechaAuditoria.Name = "dtpFechaAuditoria";

            this.lblId.Text = "ID:";
            this.lblId.Name = "lblId";

            this.lblIdEnvio.Text = "Envío:";
            this.lblIdEnvio.Name = "lblIdEnvio";

            this.lblIdMaterial.Text = "Material:";
            this.lblIdMaterial.Name = "lblIdMaterial";

            this.lblCantidad.Text = "Cantidad:";
            this.lblCantidad.Name = "lblCantidad";

            this.lblCostoUnitario.Text = "Costo Unitario:";
            this.lblCostoUnitario.Name = "lblCostoUnitario";

            this.lblCostoTotal.Text = "Costo Total:";
            this.lblCostoTotal.Name = "lblCostoTotal";

            this.lblUsrAud.Text = "Usuario Auditoría:";
            this.lblUsrAud.Name = "lblUsrAud";

            this.lblFecAud.Text = "Fecha Auditoría:";
            this.lblFecAud.Name = "lblFecAud";

            this.tableEditor.Controls.Add(this.lblId, 0, this.tableEditor.RowCount);
            this.tableEditor.Controls.Add(this.txtId, 1, this.tableEditor.RowCount++);
            this.tableEditor.Controls.Add(this.lblIdEnvio, 0, this.tableEditor.RowCount);
            this.tableEditor.Controls.Add(this.cboIdEnvio, 1, this.tableEditor.RowCount++);
            this.tableEditor.Controls.Add(this.lblIdMaterial, 0, this.tableEditor.RowCount);
            this.tableEditor.Controls.Add(this.cboIdMaterial, 1, this.tableEditor.RowCount++);
            this.tableEditor.Controls.Add(this.lblCantidad, 0, this.tableEditor.RowCount);
            this.tableEditor.Controls.Add(this.txtCantidad, 1, this.tableEditor.RowCount++);
            this.tableEditor.Controls.Add(this.lblCostoUnitario, 0, this.tableEditor.RowCount);
            this.tableEditor.Controls.Add(this.txtCostoUnitario, 1, this.tableEditor.RowCount++);
            this.tableEditor.Controls.Add(this.lblCostoTotal, 0, this.tableEditor.RowCount);
            this.tableEditor.Controls.Add(this.txtCostoTotal, 1, this.tableEditor.RowCount++);
            this.tableEditor.Controls.Add(new Label() { AutoSize = true, Width = 0, Height = 0 }, 0, this.tableEditor.RowCount);
            this.tableEditor.Controls.Add(this.chkEstado, 1, this.tableEditor.RowCount++);
            this.tableEditor.Controls.Add(this.lblUsrAud, 0, this.tableEditor.RowCount);
            this.tableEditor.Controls.Add(this.txtUsuarioAuditoria, 1, this.tableEditor.RowCount++);
            this.tableEditor.Controls.Add(this.lblFecAud, 0, this.tableEditor.RowCount);
            this.tableEditor.Controls.Add(this.dtpFechaAuditoria, 1, this.tableEditor.RowCount++);

            this.flowActions.Dock = DockStyle.Bottom;
            this.flowActions.Height = 56;
            this.flowActions.FlowDirection = FlowDirection.RightToLeft;
            this.flowActions.Padding = new Padding(0);
            this.flowActions.Margin = new Padding(0);
            this.flowActions.Name = "flowActions";

            this.btnGuardar.Text = "Guardar";
            this.btnGuardar.Width = 110;
            this.btnGuardar.Name = "btnGuardar";

            this.btnCancelar.Text = "Cancelar";
            this.btnCancelar.Width = 110;
            this.btnCancelar.Name = "btnCancelar";

            this.btnEliminar.Text = "Eliminar";
            this.btnEliminar.Width = 110;
            this.btnEliminar.Name = "btnEliminar";

            this.flowActions.Controls.Add(this.btnGuardar);
            this.flowActions.Controls.Add(this.btnCancelar);
            this.flowActions.Controls.Add(this.btnEliminar);

            this.editorWrapper.Controls.Add(this.tableEditor);
            this.editorWrapper.Controls.Add(this.flowActions);

            this.splitMain.Panel2.Controls.Add(this.editorWrapper);

            this.Controls.Add(this.splitMain);
            this.Controls.Add(this.panelTop);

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

            this.ResumeLayout(false);
        }
    }
}
