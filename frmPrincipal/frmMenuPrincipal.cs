using dominio;
using negocio;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace frmPrincipal
{
    public partial class frmPrincipal : Form
    {

        private List<Articulo> listaArticulos;
        private bool soloLectura = false;

        public frmPrincipal()
        {
            InitializeComponent();
        }

        private void agregarMarcasToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void listaClientesToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void frmPrincipal_Load(object sender, EventArgs e)
        {
            cargar();
        }

        private void cargar() 
        {
            ArticuloNegocio negocio = new ArticuloNegocio();

            listaArticulos = negocio.listar();

            try
            {
                dgvArticulos.DataSource = listaArticulos;
                ocultarColumnasArticulos();

            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.ToString());
            }
        }

        private void ocultarColumnasArticulos() 
        {
            dgvArticulos.Columns["Imagen"].Visible = false;
            dgvArticulos.Columns["Id"].Visible = false;
        }

        private void txtbusquedaLocal_TextChanged(object sender, EventArgs e)
        {
            List<Articulo> listafiltrada;

            string filtro = txtbusquedaLocal.Text;

            if (filtro.Length >= 3 && filtro != "")
                listafiltrada = listaArticulos.FindAll(x => x.Nombre.ToUpper().Contains(filtro.ToUpper()) || x.Marca.Descripcion.ToUpper().Contains(filtro.ToUpper()));
            else
                listafiltrada = listaArticulos;

            dgvArticulos.DataSource = listafiltrada;
            ocultarColumnasArticulos();

        }

        private void agregarArticuloToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAgregarArticulo ventana = new frmAgregarArticulo();
            ventana.MdiParent = this;
            ventana.FormClosed += (s, ev) => cargar();
            ventana.Show();
            
        }

        private void modificarArticuloToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Articulo seleccionado;
            seleccionado = (Articulo)dgvArticulos.CurrentRow.DataBoundItem;

            frmAgregarArticulo ventana = new frmAgregarArticulo(seleccionado);
            ventana.MdiParent = this;
            ventana.FormClosed += (s, ev) => cargar();
            ventana.Show();
        }

        private void dgvArticulos_CellContentDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
        }

        private void dgvArticulos_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            Articulo seleccionado;
            seleccionado = (Articulo)dgvArticulos.CurrentRow.DataBoundItem;

            frmAgregarArticulo ventana = new frmAgregarArticulo(seleccionado, true);
            ventana.MdiParent = this;
            ventana.FormClosed += (s, ev) => cargar();
            ventana.Show();
        }
    }
}
