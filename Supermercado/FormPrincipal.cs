
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using Supermercado.Modelos;
using Supermercado.Datos;

namespace Supermercado
{
    public partial class FormPrincipal : Form
    {
        List<Cliente> clientes = new List<Cliente>();
        List<Producto> productos = new List<Producto>();
        Dictionary<string, Producto> catalogo = new Dictionary<string, Producto>();

        public FormPrincipal()
        {
            InitializeComponent();
            CargarData();
        }

        void CargarData()
        {
            clientes = DataManager.LeerClientes();
            productos = DataManager.LeerProductos();
            catalogo = productos.ToDictionary(p => p.G15_codigo, p => p);

            dgvClientes.DataSource = clientes.Select(c => new {
                DNI = c.G15_dni,
                Nombre = c.NombreCompleto,
                Celular = c.G15_celular,
                Compras = c.G15_productosComprados.Count
            }).ToList();

            lstProductos.Items.Clear();
            foreach (var p in productos)
                lstProductos.Items.Add(p.ToString());
        }

        private void btnGuardarCliente_Click(object sender, EventArgs e)
        {
            if (!Validaciones.ValidarDniRecursivo(txtDni.Text, 0))
            {
                MessageBox.Show("DNI inválido"); return;
            }
            if (!Validaciones.ValidarCelularRecursivo(txtCelular.Text, 0))
            {
                MessageBox.Show("Celular inválido"); return;
            }

            clientes.Add(new Cliente(txtDni.Text, txtNombres.Text, txtApellidos.Text, txtCelular.Text));
            DataManager.GuardarClientes(clientes);
            CargarData();
        }


        private void btnGuardarProducto_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtCod.Text))
                {
                    MessageBox.Show("El codigo es un campo obligatorio.");
                    txtCod.Focus();
                    return;
                }
                if (string.IsNullOrWhiteSpace(txtNomProd.Text))
                {
                    MessageBox.Show("El nombre es un campo obligatorio.");
                    txtNomProd.Focus();
                    return;
                }
                if (string.IsNullOrWhiteSpace(txtCat.Text))
                {
                    MessageBox.Show("La categoria es un campo obligatorio.");
                    txtCat.Focus();
                    return;
                }
                if (!decimal.TryParse(txtPrecio.Text, out decimal precio) || precio < 0)
                {
                    MessageBox.Show("El precio debe ser un número decimal positivo.");
                    txtPrecio.Focus();
                    return;
                }
                productos.Add(new Producto(txtCod.Text, txtNomProd.Text, txtCat.Text, decimal.Parse(txtPrecio.Text)));
                DataManager.GuardarProductos(productos);
                CargarData();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            
        }

        private void btnAsignar_Click(object sender, EventArgs e)
        {
            if (dgvClientes.SelectedRows.Count == 0 || lstProductos.SelectedIndex < 0) return;

            int indexCli = dgvClientes.SelectedRows[0].Index;

            var cli = clientes[indexCli];
            var p = productos[lstProductos.SelectedIndex];

            cli.G15_productosComprados.Add(p.G15_codigo);

            DataManager.GuardarClientes(clientes);

            lblTotal.Text = "Total S/ " + cli.ObtenerTotalGastado(catalogo);
            CargarData();
        }

        private void label2_Click(object sender, EventArgs e)
        {
               
        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }
    }
}
