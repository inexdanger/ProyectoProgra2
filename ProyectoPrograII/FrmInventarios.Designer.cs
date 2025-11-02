using System.Windows.Forms;
using Krypton.Toolkit;

namespace ProyectoPrograII
{
    partial class FrmInventarios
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

        private KryptonLabel lblSucursal;
        private KryptonComboBox cmbSucursal;

        private KryptonLabel lblMaterial;
        private KryptonComboBox cmbMaterial;

        private KryptonLabel lblCantidad;
        private KryptonTextBox txtCantidad;

        private KryptonLabel lblStockMinimo;
        private KryptonTextBox txtStockMinimo;

        private KryptonLabel lblFechaUltAct;
        private DateTimePicker dtpFechaUltAct;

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

            this.lblSucursal = new KryptonLabel();
            this.cmbSucursal = new KryptonComboBox();

            this.lblMaterial = new KryptonLabel();
            this.cmbMaterial = new KryptonComboBox();

            this.lblCantidad = new KryptonLabel();
            this.txtCantidad = new KryptonTextBox();

            this.lblStockMinimo = new KryptonLabel();
            this.txtStockMinimo = new KryptonTextBox();

            this.lblFechaUltAct = new KryptonLabel();
            this.dtpFechaUltAct = new DateTimePicker();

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

            ((System.ComponentModel.ISupportInitialize)(this.cmbSucursal)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbMaterial)).BeginInit();

            this.Text = "Inventarios";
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
            this.splitMain.SplitterDistance = 720;

            this.dgv.Dock = DockStyle.Fill;
            this.dgv.ReadOnly = true;
            this.dgv.AllowUserToAddRows = false;
            this.dgv.AllowUserToDeleteRows = false;
            this.dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgv.AutoGenerateColumns = false;

            this.dgv.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "IdInventario",
                HeaderText = "ID",
                Width = 60,
                Name = "IdInventario"
            });
            this.dgv.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "IdSucursal",
                HeaderText = "IdSuc",
                Width = 70,
                Name = "IdSucursal"
            });
            this.dgv.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Sucursal",
                HeaderText = "Sucursal",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                Name = "Sucursal"
            });
            this.dgv.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "IdMaterial",
                HeaderText = "IdMat",
                Width = 70,
                Name = "IdMaterial"
            });
            this.dgv.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Material",
                HeaderText = "Material",
                Width = 180,
                Name = "Material"
            });
            this.dgv.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Cantidad",
                HeaderText = "Cantidad",
                Width = 90,
                Name = "Cantidad"
            });
            this.dgv.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "StockMinimo",
                HeaderText = "StockMin",
                Width = 90,
                Name = "StockMinimo"
            });
            this.dgv.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "FechaUltimaActualizacion",
                HeaderText = "Fec.Ult.Act",
                Width = 110,
                Name = "FechaUltimaActualizacion"
            });
            this.dgv.Columns.Add(new DataGridViewCheckBoxColumn
            {
                DataPropertyName = "Estado",
                HeaderText = "Activo",
                Width = 60,
                Name = "Estado"
            });
            this.dgv.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "UsuarioAuditoria",
                HeaderText = "UsrAud",
                Width = 90,
                Name = "UsuarioAuditoria"
            });
            this.dgv.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "FechaAuditoria",
                HeaderText = "FecAud",
                Width = 130,
                Name = "FechaAuditoria"
            });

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
            this.cmbSucursal.Width = 240;
            this.cmbMaterial.Width = 240;
            this.txtCantidad.Width = 140; this.txtCantidad.Text = "0";
            this.txtStockMinimo.Width = 140; this.txtStockMinimo.Text = "0";
            this.dtpFechaUltAct.Width = 160;
            this.dtpFechaUltAct.Format = DateTimePickerFormat.Short;

            this.chkEstado.Text = "Activo";

            this.txtUsuarioAuditoria.Width = 220;

            this.dtpFechaAuditoria.Width = 200;
            this.dtpFechaAuditoria.Format = DateTimePickerFormat.Custom;
            this.dtpFechaAuditoria.CustomFormat = "yyyy-MM-dd HH:mm:ss";

            this.lblId.Text = "ID:";
            this.lblSucursal.Text = "Sucursal:";
            this.lblMaterial.Text = "Material:";
            this.lblCantidad.Text = "Cantidad:";
            this.lblStockMinimo.Text = "Stock mínimo:";
            this.lblFechaUltAct.Text = "Fecha última act.:";
            this.lblUsrAud.Text = "Usuario Auditoría:";
            this.lblFecAud.Text = "Fecha Auditoría:";

            this.tableEditor.Controls.Add(this.lblId, 0, this.tableEditor.RowCount);
            this.tableEditor.Controls.Add(this.txtId, 1, this.tableEditor.RowCount++);
            this.tableEditor.Controls.Add(this.lblSucursal, 0, this.tableEditor.RowCount);
            this.tableEditor.Controls.Add(this.cmbSucursal, 1, this.tableEditor.RowCount++);
            this.tableEditor.Controls.Add(this.lblMaterial, 0, this.tableEditor.RowCount);
            this.tableEditor.Controls.Add(this.cmbMaterial, 1, this.tableEditor.RowCount++);
            this.tableEditor.Controls.Add(this.lblCantidad, 0, this.tableEditor.RowCount);
            this.tableEditor.Controls.Add(this.txtCantidad, 1, this.tableEditor.RowCount++);
            this.tableEditor.Controls.Add(this.lblStockMinimo, 0, this.tableEditor.RowCount);
            this.tableEditor.Controls.Add(this.txtStockMinimo, 1, this.tableEditor.RowCount++);
            this.tableEditor.Controls.Add(this.lblFechaUltAct, 0, this.tableEditor.RowCount);
            this.tableEditor.Controls.Add(this.dtpFechaUltAct, 1, this.tableEditor.RowCount++);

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
