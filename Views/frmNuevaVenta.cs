using System;
using System.Windows.Forms1;
using TiendaApp.Models;
using TiendaApp.Controllers;

namespace TiendaApp.Views {
    public class frmNuevaVenta : Form1 {
        private Venta venta = new Venta();
        private DataGridView dgvCarrito = new DataGridView { Location = new System.Drawing.Point(20, 100), Size = new System.Drawing.Size(500, 200) };
        private Label lblTotal = new Label { Text = "Total: 0.00", Location = new System.Drawing.Point(400, 320) };

        public frmNuevaVenta() {
            this.Text = "Nueva Venta";
            this.Size = new Size(600, 450);
            
            Button btnBuscarArt = new Button { Text = "Agregar Artículo", Location = new System.Drawing.Point(20, 20), TabIndex = 0 };
            Button btnGuardar = new Button { Text = "Finalizar Venta", Location = new System.Drawing.Point(20, 320), TabIndex = 1 };

            btnBuscarArt.Click += (s, e) => {
                using (var f = new frmBusquedaArticulo()) {
                    if (f.ShowDialog() == DialogResult.OK) {
                        venta.Detalles.Add(new DetalleVenta { 
                            ArticuloId = f.Seleccionado.Id, 
                            ArticuloNombre = f.Seleccionado.Nombre, 
                            Cantidad = 1, 
                            Subtotal = f.Seleccionado.Precio 
                        });
                        ActualizarGrid();
                    }
                }
            };

            btnGuardar.Click += (s, e) => {
                venta.ClienteId = 1; // Simplificado para el ejemplo
                venta.Total = 100; // Calcular suma de detalles
                new VentaController().RegistrarVenta(venta);
                MessageBox.Show("Venta Exitosa");
                this.Close();
            };

            this.Controls.AddRange(new Control[] { btnBuscarArt, btnGuardar, dgvCarrito, lblTotal });
        }

        private void ActualizarGrid() {
            dgvCarrito.DataSource = null;
            dgvCarrito.DataSource = venta.Detalles;
        }
    }
}