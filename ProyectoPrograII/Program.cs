using System;
using System.Windows.Forms;

namespace ProyectoPrograII
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            using (var login = new FrmLogin())
            {
                var result = login.ShowDialog();
                if (result != DialogResult.OK)
                    return; 
            }

            Application.Run(new Form1());
        }
    }
}
