using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using CapaDatos;
using System.Data.SqlClient;
using Entidades;


namespace ExamenPOO_PabloBlanco
{
    public partial class FormProductos : Form
    {
        public FormProductos()
        {
            InitializeComponent();
            CargarCategorias();
            CargarProveedores();
            CargarProductos();
        }

        void CargarCategorias()
        {
            using (SqlConnection con = Conexion.ObtenerConexion())
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Categoria", con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                cmbCategoria.DataSource = dt;
                cmbCategoria.DisplayMember = "NombreCategoria";
                cmbCategoria.ValueMember = "IdCategoria";
            }
        }

        void CargarProveedores()
        {
            using (SqlConnection con = Conexion.ObtenerConexion())
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Proveedor", con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                cmbProveedor.DataSource = dt;
                cmbProveedor.DisplayMember = "NombreProveedor";
                cmbProveedor.ValueMember = "IdProveedor";
            }
        }

        void CargarProductos()
        {
            dgvProductos.DataSource = ProductoDAO.ObtenerTodos();
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            Producto p = new Producto
            {
                Nombre = txtNombre.Text,
                Precio = Convert.ToDecimal(txtPrecio.Text),
                Cantidad = Convert.ToInt32(txtCantidad.Text),
                IdCategoria = Convert.ToInt32(cmbCategoria.SelectedValue),
                IdProveedor = Convert.ToInt32(cmbProveedor.SelectedValue)
            };

            ProductoDAO.Agregar(p);
            CargarProductos(); 
            LimpiarCampos();   
         }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvProductos.CurrentRow != null)
            {
                int id = Convert.ToInt32(dgvProductos.CurrentRow.Cells["IdProducto"].Value);
                DialogResult r = MessageBox.Show("¿Está seguro que desea eliminar este producto?", "Confirmar", MessageBoxButtons.YesNo);
                if (r == DialogResult.Yes)
                {
                    ProductoDAO.Eliminar(id);
                    CargarProductos();
                    LimpiarCampos();
                }
            }
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (dgvProductos.CurrentRow != null)
            {
                // Validaciones
                if (!decimal.TryParse(txtPrecio.Text, out decimal precio))
                {
                    MessageBox.Show("Precio inválido.");
                    return;
                }

                if (!int.TryParse(txtCantidad.Text, out int cantidad))
                {
                    MessageBox.Show("Cantidad inválida.");
                    return;
                }

                Producto p = new Producto
                {
                    IdProducto = Convert.ToInt32(dgvProductos.CurrentRow.Cells["IdProducto"].Value),
                    Nombre = txtNombre.Text,
                    Precio = precio,
                    Cantidad = cantidad,
                    IdCategoria = Convert.ToInt32(cmbCategoria.SelectedValue),
                    IdProveedor = Convert.ToInt32(cmbProveedor.SelectedValue)
                };

                ProductoDAO.Modificar(p);
                CargarProductos();
                LimpiarCampos();
            }
        }

        void LimpiarCampos()
        {
            txtNombre.Clear();
            txtPrecio.Clear();
            txtCantidad.Clear();
            cmbCategoria.SelectedIndex = -1;
            cmbProveedor.SelectedIndex = -1;
        }

        private void dgvProductos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow fila = dgvProductos.Rows[e.RowIndex];
                txtNombre.Text = fila.Cells["Nombre"].Value.ToString();
                txtPrecio.Text = fila.Cells["Precio"].Value.ToString();
                txtCantidad.Text = fila.Cells["Cantidad"].Value.ToString();
                cmbCategoria.SelectedValue = fila.Cells["IdCategoria"].Value;
                cmbProveedor.SelectedValue = fila.Cells["IdProveedor"].Value;
            }
        }
    }
}
