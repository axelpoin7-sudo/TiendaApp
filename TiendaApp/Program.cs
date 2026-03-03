// Program.cs
using System;
using System.Windows.Forms;
using TiendaApp.Views;

namespace TiendaApp {
    static class Program {
        [STAThread]
        static void Main() 
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            
            // CAMBIA ESTA LÍNEA:
            Application.Run( new frmMenuPrincipal() ); 
        }
    }
}