using System;
using System.Windows.Forms;
using Krypton.Toolkit;

namespace ProyectoPrograII
{
    partial class FrmEnvios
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

        private KryptonLabel lblIdEnvio;
        private KryptonTextBox txtIdEnvio;

        private KryptonLabel lblIdVenta;
        private KryptonTextBox txtIdVenta;

        private KryptonLabel lblFechaEnvio;
        private DateTimePicker dtpFechaEnvio;

        private KryptonLabel lblDireccionEnvio;
        private KryptonTextBox txtDireccionEnvio;

        private KryptonLabel lblVehiculoAsignado;
        private KryptonTextBox txtVehiculoAsignado;

        private KryptonLabel lblCostoEnvio;
        private KryptonTextBox txtCostoEnvio;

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

            this.lblIdEnvio = new KryptonLabel();
            this.txtIdEnvio = new KryptonTextBox();

            this.lblIdVenta = new KryptonLabel();
            this.txtIdVenta = new KryptonTextBox();

            this.lblFechaEnvio = new KryptonLabel();
            this.dtpFechaEnvio = new DateTimePicker();

            this.lblDireccionEnvio = new KryptonLabel();
            this.txtDireccionEnvio = new KryptonTextBox();

            this.lblVehiculoAsignado = new KryptonLabel();
            this.txtVehiculoAsignado = new KryptonTextBox();

            this.lblCostoEnvio = new KryptonLabel();
            this.txtCostoEnvio = new KryptonTextBox();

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

            this.Text = "Envíos";
            this.ClientSize = new System.Drawing.Size(1100, 700);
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
            var btnComprobanteEnvio = new Krypton.Toolkit.KryptonButton();
            btnComprobanteEnvio.Name = "btnComprobanteEnvio";
            btnComprobanteEnvio.Text = "Guía de Envío (PDF)";
            btnComprobanteEnvio.Width = 170;
            btnComprobanteEnvio.Height = 32;

            btnComprobanteEnvio.Left = 490;
            btnComprobanteEnvio.Top = 10;

            btnComprobanteEnvio.Click += btnComprobanteEnvio_Click;

            this.panelTop.Controls.Add(btnComprobanteEnvio);
            this.splitMain.Dock = DockStyle.Fill;
            this.splitMain.Orientation = Orientation.Vertical;
            this.splitMain.SplitterDistance = 650;

            this.dgv.Dock = DockStyle.Fill;
            this.dgv.ReadOnly = true;
            this.dgv.AllowUserToAddRows = false;
            this.dgv.AllowUserToDeleteRows = false;
            this.dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgv.AutoGenerateColumns = true;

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

            this.txtIdEnvio.Width = 140;
            this.txtIdEnvio.ReadOnly = true;
            this.txtIdEnvio.Text = "0";

            this.txtIdVenta.Width = 140;

            this.dtpFechaEnvio.Width = 200;
            this.dtpFechaEnvio.Format = DateTimePickerFormat.Short;

            this.txtDireccionEnvio.Width = 280;

            this.txtVehiculoAsignado.Width = 220;

            this.txtCostoEnvio.Width = 140;
            this.txtCostoEnvio.Text = "0.00";

            this.chkEstado.Text = "Activo";

            this.txtUsuarioAuditoria.Width = 200;
            this.txtUsuarioAuditoria.ReadOnly = true;

            this.dtpFechaAuditoria.Width = 200;
            this.dtpFechaAuditoria.Format = DateTimePickerFormat.Custom;
            this.dtpFechaAuditoria.CustomFormat = "yyyy-MM-dd HH:mm:ss";
            this.dtpFechaAuditoria.Enabled = false;

            this.lblIdEnvio.Text = "ID Envío:";
            this.lblIdVenta.Text = "ID Venta:";
            this.lblFechaEnvio.Text = "Fecha Envío:";
            this.lblDireccionEnvio.Text = "Dirección Envío:";
            this.lblVehiculoAsignado.Text = "Vehículo Asignado:";
            this.lblCostoEnvio.Text = "Costo Envío:";
            this.lblUsrAud.Text = "Usuario Auditoría:";
            this.lblFecAud.Text = "Fecha Auditoría:";

            this.tableEditor.Controls.Add(this.lblIdEnvio, 0, this.tableEditor.RowCount);
            this.tableEditor.Controls.Add(this.txtIdEnvio, 1, this.tableEditor.RowCount++);
            this.tableEditor.Controls.Add(this.lblIdVenta, 0, this.tableEditor.RowCount);
            this.tableEditor.Controls.Add(this.txtIdVenta, 1, this.tableEditor.RowCount++);
            this.tableEditor.Controls.Add(this.lblFechaEnvio, 0, this.tableEditor.RowCount);
            this.tableEditor.Controls.Add(this.dtpFechaEnvio, 1, this.tableEditor.RowCount++);
            this.tableEditor.Controls.Add(this.lblDireccionEnvio, 0, this.tableEditor.RowCount);
            this.tableEditor.Controls.Add(this.txtDireccionEnvio, 1, this.tableEditor.RowCount++);
            this.tableEditor.Controls.Add(this.lblVehiculoAsignado, 0, this.tableEditor.RowCount);
            this.tableEditor.Controls.Add(this.txtVehiculoAsignado, 1, this.tableEditor.RowCount++);
            this.tableEditor.Controls.Add(this.lblCostoEnvio, 0, this.tableEditor.RowCount);
            this.tableEditor.Controls.Add(this.txtCostoEnvio, 1, this.tableEditor.RowCount++);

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
