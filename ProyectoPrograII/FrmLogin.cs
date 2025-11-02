using System;
using System.Data.SqlClient;
using System.Windows.Forms;
using Krypton.Toolkit;
using Datos;
using Entidades;

namespace ProyectoPrograII
{
    public partial class FrmLogin : KryptonForm
    {
        private readonly UsuarioDatos _repo = new UsuarioDatos();
        private readonly ErrorProvider _ep = new ErrorProvider();

        public FrmLogin()
        {
            InitializeComponent();

            _ep.BlinkStyle = ErrorBlinkStyle.NeverBlink;
            lblError.Visible = false;

            btnEntrar.Click += BtnEntrar_Click;
            btnCancelar.Click += BtnCancelar_Click;
            txtClave.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) BtnEntrar_Click(s, e); };
            txtUsuario.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) BtnEntrar_Click(s, e); };
        }

        private bool ValidateLogin()
        {
            _ep.Clear();
            bool ok = true;

            if (string.IsNullOrWhiteSpace(txtUsuario.Text))
            {
                _ep.SetError(txtUsuario, "Ingresa tu usuario.");
                ok = false;
            }
            if (string.IsNullOrWhiteSpace(txtClave.Text))
            {
                _ep.SetError(txtClave, "Ingresa tu contraseña.");
                ok = false;
            }

            return ok;
        }

        private void BtnEntrar_Click(object sender, EventArgs e)
        {
            if (!ValidateLogin())
                return;

            try
            {
                var usuario = txtUsuario.Text.Trim();
                var clave = txtClave.Text.Trim();

                var u = _repo.Autenticar(usuario, clave);
                if (u == null)
                {
                    lblError.Text = "Usuario o contraseña incorrectos o cuenta inactiva.";
                    lblError.Visible = true;
                    txtClave.Clear();
                    txtClave.Focus();
                    return;
                }

                Sesion.UsuarioActual = u;

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Error de conexión con la base de datos: " + ex.Message,
                    "Error de conexión", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo iniciar sesión: " + ex.Message,
                    "Login", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnCancelar_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
