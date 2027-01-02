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
using System.IO;
using System.Configuration;
using System.Runtime.CompilerServices;


namespace frmPrincipal
{
    public partial class frmAgregarArticulo : Form
    {

        private Articulo articulo = null;
        private OpenFileDialog archivo = null;
        private bool soloLectura = false;
        public frmAgregarArticulo()
        {
            InitializeComponent();
        }

        public frmAgregarArticulo(Articulo articulo, bool soloLectura = false) 
        {
            InitializeComponent();
            this.articulo = articulo;
            this.soloLectura = soloLectura;
        }

        private void frmAgregarArticulo_Load(object sender, EventArgs e)
        {
            CategoriaNegocio negocio = new CategoriaNegocio();
            MarcaNegocio negociomarca = new MarcaNegocio();
            try
            {
                cboCategoria.DataSource = negocio.listar();
                cboCategoria.ValueMember = "Id";
                cboCategoria.DisplayMember = "Descripcion";
                cboMarca.DataSource = negociomarca.listar();
                cboMarca.ValueMember = "Id";
                cboMarca.DisplayMember = "Descripcion";

                if (articulo != null) 
                {
                    if (soloLectura)
                    {
                        gbxAgregarArticulo.Text = "Detalle Articulo";
                        btnAgregar.Visible = false;
                        btnImagenLocal.Visible = false;
                        lblImagen.Visible = false;
                        txtImagen.Visible = false;

                        txtCodigo.Text = articulo.Codigo;
                        txtCodigo.ReadOnly = true;
                        txtNombre.Text = articulo.Nombre;
                        txtNombre.ReadOnly = true;
                        txtDescripcion.Text = articulo.Descripcion;
                        txtDescripcion.ReadOnly = true;
                        txtPrecio.Text = articulo.Precio.ToString();
                        txtPrecio.ReadOnly = true;
                        txtImagen.Text = articulo.Imagen;
                        txtImagen.ReadOnly = true;
                        cargarImagen(txtImagen.Text);
                        cboCategoria.SelectedValue = articulo.Categoria.Id;
                        cboCategoria.Enabled = false;
                        cboMarca.SelectedValue = articulo.Marca.Id;
                        cboMarca.Enabled = false;
                    }
                    else 
                    {
                        gbxAgregarArticulo.Text = "Modificar Articulo";
                        btnAgregar.Text = "Modificar";

                        txtCodigo.Text = articulo.Codigo;
                        txtNombre.Text = articulo.Nombre;
                        txtDescripcion.Text = articulo.Descripcion;
                        txtPrecio.Text = articulo.Precio.ToString();
                        txtImagen.Text = articulo.Imagen;
                        cargarImagen(txtImagen.Text);
                        cboCategoria.SelectedValue = articulo.Categoria.Id;
                        cboMarca.SelectedValue = articulo.Marca.Id;
                    }
                    
                }

            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.ToString());
            }
            
        }

        private void gbxAgregarArticulo_Enter(object sender, EventArgs e)
        {

        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            Close();    
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            ArticuloNegocio negocio = new ArticuloNegocio();

            try
            {
                if (txtCodigo.Text != "")
                {
                    if (articulo == null)
                        articulo = new Articulo();

                    articulo.Codigo = txtCodigo.Text;
                    articulo.Nombre = txtNombre.Text;
                    articulo.Descripcion = txtDescripcion.Text;
                    articulo.Precio = decimal.Parse(txtPrecio.Text);
                    articulo.Imagen = txtImagen.Text;
                    articulo.Categoria = (Categoria)cboCategoria.SelectedItem;
                    articulo.Marca = (Marca)cboMarca.SelectedItem;

                    if (articulo.Id != 0)
                    {
                        negocio.modificar(articulo);
                        MessageBox.Show("Modificado con exito!");
                    }
                    else 
                    {
                        negocio.agregar(articulo);
                        MessageBox.Show("Agegado exitosamente");
                    }

                    Close();
                }
                else
                    MessageBox.Show("El campo Codigo no puede estar vacio");

            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.ToString());
            }
            finally 
            {
                
            }


        }

        private void txtImagen_Leave(object sender, EventArgs e)
        {
            cargarImagen(txtImagen.Text);
        }

        private void cargarImagen(string imagen) 
        {
            try
            {
                pbxArticulo.Load(imagen);
            }
            catch (Exception)
            {
                pbxArticulo.Load("https://img.magnific.com/vector-premium/icono-marcador-posicion-imagen_990473-9495.jpg?semt=ais_hybrid&w=740&q=80");
            }
        }

        private void btnImagenLocal_Click(object sender, EventArgs e)
        {
            archivo = new OpenFileDialog();
            archivo.Filter = "jpg|*.jpg;|png|*.png";

            if (archivo.ShowDialog() == DialogResult.OK) 
            {
                txtImagen.Text = archivo.FileName;
                cargarImagen(archivo.FileName);

                // File.Copy(archivo.FileName, ConfigurationManager.);
            }
        }

        private void frmAgregarArticulo_Leave(object sender, EventArgs e)
        {
          
        }
    }
}
