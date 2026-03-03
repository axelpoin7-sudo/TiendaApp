using System;
using System.Drawing;
using System.Windows.Forms;

namespace TiendaApp.Views 
{
    public class frmMenuPrincipal : Form {
        public frmMenuPrincipal () 
        {
            // Configuración de la Ventana
            this.Text = "Sistema de Ventas - Menú Principal";
            this.Size = new Size(400, 500);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(240, 240, 240);

            // Título
            Label lblTitulo = new Label {
                Text = "TIENDA APP v1.0",
                Font = new Font("Arial", 18, FontStyle.Bold),
                Location = new Point(0, 30),
                Size = new Size(400, 40),
                TextAlign = ContentAlignment.MiddleCenter
            };

            // Botones
            Button btnClientes = CrearBoton("Gestión de Clientes", 100);
            Button btnArticulos = CrearBoton("Gestión de Artículos", 170);
            Button btnNuevaVenta = CrearBoton("NUEVA VENTA", 240, Color.DarkGreen, Color.White);
            Button btnHistorial = CrearBoton("Historial de Ventas", 310);
            Button btnSalir = CrearBoton("Cerrar Sistema", 400, Color.DarkRed, Color.White);

            // Eventos de Navegación
            btnNuevaVenta.Click += (s, e) => {
                frmNuevaVenta ventanaVenta = new frmNuevaVenta();
                ventanaVenta.ShowDialog(); // Abrir como Modal
            };

            btnSalir.Click += (s, e) => Application.Exit();

            // Agregar controles
            this.Controls.AddRange(new Control[] { lblTitulo, btnClientes, btnArticulos, btnNuevaVenta, btnHistorial, btnSalir });
        }

        // Método auxiliar para crear botones uniformes
        private Button CrearBoton(string texto, int y, Color? fondo = null, Color? textoColor = null) 
        {
            Button btn = new Button 
            {
                Text = texto,
                Location = new Point(50, y),
                Size = new Size(300, 50),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                BackColor = fondo ?? Color.White,
                ForeColor = textoColor ?? Color.Black
            };
            return btn;
        }
    }
}