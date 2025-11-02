namespace ProyectoPrograII
{
    partial class FrmDistribuidores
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

        private Krypton.Toolkit.KryptonLabel lblNombre;
        private Krypton.Toolkit.KryptonTextBox txtNombre;

        private Krypton.Toolkit.KryptonLabel lblTelefono;
        private Krypton.Toolkit.KryptonTextBox txtTelefono;

        private Krypton.Toolkit.KryptonLabel lblCorreo;
        private Krypton.Toolkit.KryptonTextBox txtCorreo;

        private Krypton.Toolkit.KryptonLabel lblDireccion;
        private Krypton.Toolkit.KryptonTextBox txtDireccion;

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

            this.lblNombre = new Krypton.Toolkit.KryptonLabel();
            this.txtNombre = new Krypton.Toolkit.KryptonTextBox();

            this.lblTelefono = new Krypton.Toolkit.KryptonLabel();
            this.txtTelefono = new Krypton.Toolkit.KryptonTextBox();

            this.lblCorreo = new Krypton.Toolkit.KryptonLabel();
            this.txtCorreo = new Krypton.Toolkit.KryptonTextBox();

            this.lblDireccion = new Krypton.Toolkit.KryptonLabel();
            this.txtDireccion = new Krypton.Toolkit.KryptonTextBox();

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

            this.Text = "Distribuidores";
            this.ClientSize = new System.Drawing.Size(1100, 650);

            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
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

            this.splitMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitMain.Orientation = System.Windows.Forms.Orientation.Vertical;
            this.splitMain.SplitterDistance = 650;

            this.dgv.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgv.ReadOnly = true;
            this.dgv.AllowUserToAddRows = false;
            this.dgv.AllowUserToDeleteRows = false;
            this.dgv.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgv.AutoGenerateColumns = false;

            this.dgv.Columns.Add(new System.Windows.Forms.DataGridViewTextBoxColumn
            {
                DataPropertyName = "IdDistribuidor",
                HeaderText = "ID",
                Width = 70
            });
            this.dgv.Columns.Add(new System.Windows.Forms.DataGridViewTextBoxColumn
            {
                DataPropertyName = "Nombre",
                HeaderText = "Nombre",
                AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill
            });
            this.dgv.Columns.Add(new System.Windows.Forms.DataGridViewTextBoxColumn
            {
                DataPropertyName = "Telefono",
                HeaderText = "Teléfono",
                Width = 110
            });
            this.dgv.Columns.Add(new System.Windows.Forms.DataGridViewTextBoxColumn
            {
                DataPropertyName = "Correo",
                HeaderText = "Correo",
                Width = 160
            });
            this.dgv.Columns.Add(new System.Windows.Forms.DataGridViewTextBoxColumn
            {
                DataPropertyName = "Direccion",
                HeaderText = "Dirección",
                Width = 200
            });
            this.dgv.Columns.Add(new System.Windows.Forms.DataGridViewCheckBoxColumn
            {
                DataPropertyName = "Estado",
                HeaderText = "Activo",
                Width = 60
            });
            this.dgv.Columns.Add(new System.Windows.Forms.DataGridViewTextBoxColumn
            {
                DataPropertyName = "UsuarioAuditoria",
                HeaderText = "UsrAud",
                Width = 90
            });
            this.dgv.Columns.Add(new System.Windows.Forms.DataGridViewTextBoxColumn
            {
                DataPropertyName = "FechaAuditoria",
                HeaderText = "FecAud",
                Width = 140
            });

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

            this.txtId.Width = 140; this.txtId.ReadOnly = true; this.txtId.Text = "0";
            this.txtNombre.Width = 260;
            this.txtTelefono.Width = 200;
            this.txtCorreo.Width = 260;
            this.txtDireccion.Width = 260;
            this.chkEstado.Text = "Activo";
            this.txtUsuarioAuditoria.Width = 220;
            this.dtpFechaAuditoria.Width = 220;
            this.dtpFechaAuditoria.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpFechaAuditoria.CustomFormat = "yyyy-MM-dd HH:mm:ss";

            this.lblId.Text = "ID:";
            this.lblNombre.Text = "Nombre:";
            this.lblTelefono.Text = "Teléfono:";
            this.lblCorreo.Text = "Correo:";
            this.lblDireccion.Text = "Dirección:";
            this.lblUsrAud.Text = "Usuario Auditoría:";
            this.lblFecAud.Text = "Fecha Auditoría:";

            this.tableEditor.Controls.Add(this.lblId, 0, this.tableEditor.RowCount);
            this.tableEditor.Controls.Add(this.txtId, 1, this.tableEditor.RowCount++);
            this.tableEditor.Controls.Add(this.lblNombre, 0, this.tableEditor.RowCount);
            this.tableEditor.Controls.Add(this.txtNombre, 1, this.tableEditor.RowCount++);
            this.tableEditor.Controls.Add(this.lblTelefono, 0, this.tableEditor.RowCount);
            this.tableEditor.Controls.Add(this.txtTelefono, 1, this.tableEditor.RowCount++);
            this.tableEditor.Controls.Add(this.lblCorreo, 0, this.tableEditor.RowCount);
            this.tableEditor.Controls.Add(this.txtCorreo, 1, this.tableEditor.RowCount++);
            this.tableEditor.Controls.Add(this.lblDireccion, 0, this.tableEditor.RowCount);
            this.tableEditor.Controls.Add(this.txtDireccion, 1, this.tableEditor.RowCount++);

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
