using System;
using System.Drawing;
using System.Windows.Forms;
using TiendaApp.Models;

namespace TiendaApp.Views {
    public class frmBusquedaArticulo : Form {
        public Articulo Seleccionado { get; private set; }
        private DataGridView dgv = new DataGridView { Dock = DockStyle.Fill, SelectionMode = DataGridViewSelectionMode.FullRowSelect };

        public frmBusquedaArticulo() {
            this.Text = "Buscar Artículo - Doble Clic para seleccionar";
            this.Size = new Size(500, 300);
            this.KeyPreview = true;
            this.KeyDown += (s, e) => { if (e.KeyCode == Keys.Escape) this.Close(); };
            
            dgv.DoubleClick += (s, e) => {
                if (dgv.CurrentRow != null) {
                    Seleccionado = new Articulo { 
                        Id = (int)dgv.CurrentRow.Cells[0].Value, 
                        Nombre = dgv.CurrentRow.Cells[1].Value.ToString(),
                        Precio = (decimal)dgv.CurrentRow.Cells[2].Value
                    };
                    this.DialogResult = DialogResult.OK;
                }
            };
            this.Controls.Add(dgv);
            // Simulación de carga (aquí deberías llamar a la DB)
            dgv.Columns.Add("Id", "ID"); dgv.Columns.Add("Nombre", "Nombre"); dgv.Columns.Add("Precio", "Precio");
            dgv.Rows.Add(1, "Laptop", 800.00); dgv.Rows.Add(2, "Mouse", 20.00);
        }
    }
}