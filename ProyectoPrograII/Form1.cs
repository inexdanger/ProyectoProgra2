using System;
using System.Windows.Forms;
using Krypton.Toolkit;
using FontAwesome.Sharp;
using Entidades;

namespace ProyectoPrograII
{
    public partial class Form1 : KryptonForm
    {
        private Panel pnlSide;
        private Panel pnlContent;
        private StatusStrip status;
        private ToolStripStatusLabel lblUser;

        private FlowLayoutPanel navScrollPanel;

        private IconButton btnRoles, btnUsuarios, btnEmpleados;
        private IconButton btnClientes, btnDistribuidores, btnSucursales, btnMateriales;
        private IconButton btnInventarios, btnVentas, btnDetalleVentas;
        private IconButton btnEnvios, btnDetalleEnvio;
        private IconButton btnPagoClientes, btnPagoDistribuidores, btnPagoEmpleados;
        private IconButton btnDashVentas, btnDashEnvios, btnDashInventario;
        private IconButton btnRptVentas, btnRptInventario, btnRptPagos;

        public Form1()
        {
            InitializeComponent();
            BuildLayout();
            ApplyPermissions();
        }

        private void BuildLayout()
        {
            Text = "ProyectoPrograII";
            Width = 1800;
            Height = 900;
            StartPosition = FormStartPosition.CenterScreen;

            pnlSide = new Panel
            {
                Dock = DockStyle.Left,
                Width = 220,
                BackColor = System.Drawing.Color.FromArgb(32, 37, 45)
            };

            navScrollPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                Padding = new Padding(0, 10, 0, 10),
                BackColor = System.Drawing.Color.FromArgb(32, 37, 45)
            };

            pnlSide.Controls.Add(navScrollPanel);

            pnlContent = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = System.Drawing.Color.FromArgb(245, 246, 248)
            };

            status = new StatusStrip();
            lblUser = new ToolStripStatusLabel();
            status.Items.Add(lblUser);

            Controls.Add(status);
            Controls.Add(pnlContent);
            Controls.Add(pnlSide);

            btnRoles = MakeNav("Roles", IconChar.UserShield, (s, e) => OpenChild(new FrmRoles()));
            btnUsuarios = MakeNav("Usuarios", IconChar.UserCog, (s, e) => OpenChild(new FrmUsuarios()));
            btnEmpleados = MakeNav("Empleados", IconChar.IdCard, (s, e) => OpenChild(new FrmEmpleados()));

            btnClientes = MakeNav("Clientes", IconChar.AddressBook, (s, e) => OpenChild(new FrmClientes()));
            btnDistribuidores = MakeNav("Distribuidores", IconChar.Truck, (s, e) => OpenChild(new FrmDistribuidores()));
            btnSucursales = MakeNav("Sucursales", IconChar.Store, (s, e) => OpenChild(new FrmSucursales()));
            btnMateriales = MakeNav("Materiales", IconChar.Wrench, (s, e) => OpenChild(new FrmMateriales()));

            btnInventarios = MakeNav("Inventarios", IconChar.BoxesStacked, (s, e) => OpenChild(new FrmInventarios()));
            btnVentas = MakeNav("Ventas", IconChar.CashRegister, (s, e) => OpenChild(new FrmVentas()));
            btnDetalleVentas = MakeNav("Detalle Ventas", IconChar.ClipboardList, (s, e) => OpenChild(new FrmDetalleVentas()));

            btnEnvios = MakeNav("Envíos", IconChar.TruckFast, (s, e) => OpenChild(new FrmEnvios()));
            btnDetalleEnvio = MakeNav("Detalle Envío", IconChar.BoxOpen, (s, e) => OpenChild(new FrmDetalleEnvio()));

            btnPagoClientes = MakeNav("Pago Clientes", IconChar.MoneyBillWave, (s, e) => OpenChild(new FrmPagosClientes()));
            btnPagoDistribuidores = MakeNav("Pago Distribuidores", IconChar.HandHoldingUsd, (s, e) => OpenChild(new FrmPagosDistribuidores()));
            btnPagoEmpleados = MakeNav("Pago Empleados", IconChar.MoneyCheckAlt, (s, e) => OpenChild(new FrmPagoEmpleados()));

            btnDashVentas = MakeNav("Dash Ventas", IconChar.ChartBar, (s, e) => OpenChild(new FrmDashVentas()));
            btnDashEnvios = MakeNav("Dash Envíos", IconChar.ChartLine, (s, e) => OpenChild(new FrmDashEnvios()));
            btnDashInventario = MakeNav("Dash Inventario", IconChar.ChartPie, (s, e) => OpenChild(new FrmDashInventario()));

            btnRptVentas = MakeNav("Rpt. Ventas", IconChar.FileInvoice, (s, e) => OpenChild(new FrmReporteVentas()));
            btnRptInventario = MakeNav("Rpt. Inventario", IconChar.FileAlt, (s, e) => OpenChild(new FrmReporteInventario()));
            btnRptPagos = MakeNav("Rpt. Pagos", IconChar.FileInvoiceDollar, (s, e) => OpenChild(new FrmReportePagos()));

            navScrollPanel.Controls.Add(btnRoles);
            navScrollPanel.Controls.Add(btnUsuarios);
            navScrollPanel.Controls.Add(btnEmpleados);

            navScrollPanel.Controls.Add(SeparatorLabel("CATÁLOGOS"));
            navScrollPanel.Controls.Add(btnClientes);
            navScrollPanel.Controls.Add(btnDistribuidores);
            navScrollPanel.Controls.Add(btnSucursales);
            navScrollPanel.Controls.Add(btnMateriales);

            navScrollPanel.Controls.Add(SeparatorLabel("OPERACIÓN"));
            navScrollPanel.Controls.Add(btnInventarios);
            navScrollPanel.Controls.Add(btnVentas);
            navScrollPanel.Controls.Add(btnDetalleVentas);
            navScrollPanel.Controls.Add(btnEnvios);
            navScrollPanel.Controls.Add(btnDetalleEnvio);

            navScrollPanel.Controls.Add(SeparatorLabel("PAGOS"));
            navScrollPanel.Controls.Add(btnPagoClientes);
            navScrollPanel.Controls.Add(btnPagoDistribuidores);
            navScrollPanel.Controls.Add(btnPagoEmpleados);

            navScrollPanel.Controls.Add(SeparatorLabel("GERENCIAL / REPORTES"));
            navScrollPanel.Controls.Add(btnDashVentas);
            navScrollPanel.Controls.Add(btnDashEnvios);
            navScrollPanel.Controls.Add(btnDashInventario);
            navScrollPanel.Controls.Add(btnRptVentas);
            navScrollPanel.Controls.Add(btnRptInventario);
            navScrollPanel.Controls.Add(btnRptPagos);

            lblUser.Text = Sesion.IsLogged
                ? $"Usuario: {Sesion.UsuarioActual.NombreUsuario} | Rol: {Sesion.UsuarioActual.IdRol}"
                : "No autenticado";

            var btnLogout = new ToolStripDropDownButton("Cerrar Sesión");
            btnLogout.ForeColor = System.Drawing.Color.DarkRed;
            btnLogout.Click += (s, e) =>
            {
                if (MessageBox.Show("¿Deseas cerrar sesión?", "Confirmar",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    Entidades.Sesion.UsuarioActual = null;

                    using (var login = new FrmLogin())
                    {
                        var result = login.ShowDialog();
                        if (result == DialogResult.OK)
                        {
                            lblUser.Text = $"Usuario: {Entidades.Sesion.UsuarioActual.NombreUsuario} | Rol: {Entidades.Sesion.UsuarioActual.IdRol}";
                            ApplyPermissions();
                        }
                        else
                        {
                            Close();
                        }
                    }
                }
            };
            status.Items.Add(new ToolStripSeparator());
            status.Items.Add(btnLogout);
        }

        private IconButton MakeNav(string text, IconChar icon, EventHandler onClick)
        {
            var b = new IconButton
            {
                Width = 200, 
                Height = 44,
                Text = "   " + text,
                TextAlign = System.Drawing.ContentAlignment.MiddleLeft,
                IconChar = icon,
                IconSize = 20,
                IconColor = System.Drawing.Color.White,
                FlatStyle = FlatStyle.Flat,
                ForeColor = System.Drawing.Color.White,
                BackColor = System.Drawing.Color.FromArgb(32, 37, 45),
                Cursor = Cursors.Hand,
                Padding = new Padding(10, 0, 0, 0),
                Margin = new Padding(10, 4, 10, 0) 
            };

            b.FlatAppearance.BorderSize = 0;
            b.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(45, 50, 60);
            b.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(60, 65, 75);

            b.Click += onClick;
            return b;
        }

        private Label SeparatorLabel(string text)
        {
            return new Label
            {
                AutoSize = false,
                Width = 200,
                Height = 28,
                Text = "   " + text,
                ForeColor = System.Drawing.Color.FromArgb(120, 130, 140),
                BackColor = System.Drawing.Color.FromArgb(32, 37, 45),
                Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold),
                TextAlign = System.Drawing.ContentAlignment.BottomLeft,
                Margin = new Padding(10, 16, 10, 4)
            };
        }

        private void OpenChild(Form child)
        {
            foreach (Control c in pnlContent.Controls) c.Dispose();
            pnlContent.Controls.Clear();

            child.TopLevel = false;
            child.FormBorderStyle = FormBorderStyle.None;
            child.Dock = DockStyle.Fill;
            pnlContent.Controls.Add(child);
            child.Show();
        }

        private void ApplyPermissions()
        {
            bool admin = Sesion.UsuarioActual?.IdRol == 1;
            bool ventas = Sesion.UsuarioActual?.IdRol == 2;
            bool bodega = Sesion.UsuarioActual?.IdRol == 3;

            if (!Sesion.IsLogged || admin) return;

            if (ventas)
            {
                btnRoles.Visible = false;
                btnUsuarios.Visible = false;
                btnInventarios.Visible = false;
                btnPagoDistribuidores.Visible = false;
                btnPagoEmpleados.Visible = false;
            }

            if (bodega)
            {
                btnVentas.Visible = false;
                btnDetalleVentas.Visible = false;
                btnPagoClientes.Visible = false;
            }
        }
    }
}
