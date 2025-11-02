using System.Windows.Forms;
using Krypton.Toolkit;

namespace ProyectoPrograII
{
    partial class FrmLogin
    {
        private KryptonPanel panelMain;
        private KryptonLabel lblTitulo;
        private KryptonLabel lblUsuario;
        private KryptonTextBox txtUsuario;
        private KryptonLabel lblClave;
        private KryptonTextBox txtClave;
        private KryptonButton btnEntrar;
        private KryptonButton btnCancelar;
        private KryptonLabel lblError;

        private void InitializeComponent()
        {
            this.panelMain = new KryptonPanel();
            this.lblTitulo = new KryptonLabel();
            this.lblUsuario = new KryptonLabel();
            this.txtUsuario = new KryptonTextBox();
            this.lblClave = new KryptonLabel();
            this.txtClave = new KryptonTextBox();
            this.btnEntrar = new KryptonButton();
            this.btnCancelar = new KryptonButton();
            this.lblError = new KryptonLabel();

            ((System.ComponentModel.ISupportInitialize)(this.panelMain)).BeginInit();
            this.panelMain.SuspendLayout();

            this.Text = "Iniciar Sesión";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.ClientSize = new System.Drawing.Size(420, 260);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.AcceptButton = this.btnEntrar;
            this.CancelButton = this.btnCancelar;

            this.panelMain.Dock = DockStyle.Fill;
            this.panelMain.Padding = new Padding(20);

            this.lblTitulo.Text = "Ferretería 502 - Acceso";
            this.lblTitulo.Location = new System.Drawing.Point(20, 15);
            this.lblTitulo.StateCommon.ShortText.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);

            this.lblUsuario.Text = "Usuario:";
            this.lblUsuario.Location = new System.Drawing.Point(20, 60);
            this.txtUsuario.Location = new System.Drawing.Point(120, 58);
            this.txtUsuario.Width = 260;

            this.lblClave.Text = "Clave:";
            this.lblClave.Location = new System.Drawing.Point(20, 100);
            this.txtClave.Location = new System.Drawing.Point(120, 98);
            this.txtClave.Width = 260;
            this.txtClave.PasswordChar = '●';

            this.lblError.Text = " ";
            this.lblError.Location = new System.Drawing.Point(20, 135);
            this.lblError.StateCommon.ShortText.Color1 = System.Drawing.Color.Firebrick;
            this.lblError.Visible = false;

            this.btnEntrar.Text = "Entrar";
            this.btnEntrar.Location = new System.Drawing.Point(200, 170);
            this.btnEntrar.Width = 90;
            this.btnEntrar.Click += new System.EventHandler(this.BtnEntrar_Click);

            this.btnCancelar.Text = "Cancelar";
            this.btnCancelar.Location = new System.Drawing.Point(290, 170);
            this.btnCancelar.Width = 90;
            this.btnCancelar.Click += new System.EventHandler(this.BtnCancelar_Click);

            this.panelMain.Controls.Add(this.lblTitulo);
            this.panelMain.Controls.Add(this.lblUsuario);
            this.panelMain.Controls.Add(this.txtUsuario);
            this.panelMain.Controls.Add(this.lblClave);
            this.panelMain.Controls.Add(this.txtClave);
            this.panelMain.Controls.Add(this.lblError);
            this.panelMain.Controls.Add(this.btnEntrar);
            this.panelMain.Controls.Add(this.btnCancelar);
            this.Controls.Add(this.panelMain);

            ((System.ComponentModel.ISupportInitialize)(this.panelMain)).EndInit();
            this.panelMain.ResumeLayout(false);
            this.panelMain.PerformLayout();
        }
    }
}
