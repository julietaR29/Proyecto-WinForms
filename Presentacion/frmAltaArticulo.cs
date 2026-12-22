
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using dominio;
using Negocio;
using System.Configuration;

namespace Presentacion
{
    public partial class frmAltaArticulo : Form
    {
        private Articulo articulo = null;
        private OpenFileDialog archivo = null;
        public frmAltaArticulo()
        {
            InitializeComponent();
        }
        public frmAltaArticulo(Articulo seleccionado)
        {
            InitializeComponent();
            articulo = seleccionado;
            Text = "Modificar Articulo";
        }
        public void configurarDetalle()
        {
            this.Text = "Detalle del Articulo";
            txtCodigo.ReadOnly = true;
            txtNombre.ReadOnly = true;
            txtDescripcion.ReadOnly = true;
            txtImagen.ReadOnly = true;
            txtPrecio.ReadOnly = true;

            cboCategoria.Enabled = false;
            cboMarca.Enabled = false;

            btnAceptar.Visible = false;

            btnCancelar.Text = "Cerrar";
           

        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            List<string> faltan = new List<string>();
            if (string.IsNullOrWhiteSpace(txtCodigo.Text)) faltan.Add("Código");
            if (string.IsNullOrWhiteSpace(txtNombre.Text)) faltan.Add("Nombre");
            if (!decimal.TryParse(txtPrecio.Text, out decimal precio)) faltan.Add("Precio");

            if (faltan.Count > 0)
            {
                MessageBox.Show("Completá: " + string.Join(", ", faltan), "Campos incompletos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            ArticuloNegocio negocio = new ArticuloNegocio();
            try
            {
                if (articulo == null)
                    articulo = new Articulo();

                articulo.Codigo = txtCodigo.Text;
                articulo.Nombre = txtNombre.Text;
                articulo.Descripcion = txtDescripcion.Text;
                articulo.Marca = (Marca)cboMarca.SelectedItem;
                articulo.Categoria = (Categoria)cboCategoria.SelectedItem;
                articulo.Imagen = txtImagen.Text;
                articulo.Precio = precio;

                // La imagen local se copia a la carpeta de la app ANTES de guardar,
                // y en la BD se guarda la ruta de la COPIA
                if (archivo != null && !(txtImagen.Text.ToUpper().Contains("HTTP")))
                {
                    string carpetaImagenes = Path.Combine(
                        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                        ConfigurationManager.AppSettings["images-folder"]);
                    Directory.CreateDirectory(carpetaImagenes);
                    string destino = Path.Combine(carpetaImagenes, archivo.SafeFileName);
                    File.Copy(archivo.FileName, destino, true);
                    articulo.Imagen = destino;
                }

                if (articulo.Id != 0)
                {
                    negocio.modificar(articulo);
                    MessageBox.Show("Modificado exitosamente");
                }
                else
                {
                    negocio.agregar(articulo);
                    MessageBox.Show("Creado exitosamente");
                }
                Close();
            }
            catch (Exception ex)
            {
                File.AppendAllText("errores.log", DateTime.Now + Environment.NewLine + ex + Environment.NewLine + Environment.NewLine);
                MessageBox.Show("No se pudo guardar el articulo.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void frmAltaArticulo_Load(object sender, EventArgs e)
        {
            MarcaNegocio marca = new MarcaNegocio();
            CategoriaNegocio categoria = new CategoriaNegocio();
            try
            {
                cboMarca.DataSource = marca.Listar();
                cboMarca.ValueMember = "Id";
                cboMarca.DisplayMember = "Descripcion";
                cboCategoria.DataSource = categoria.Listar();
                cboCategoria.ValueMember = "Id";
                cboCategoria.DisplayMember = "Descripcion";

                if(articulo != null)
                {
                    txtCodigo.Text = articulo.Codigo;
                    txtNombre.Text = articulo.Nombre;
                    txtDescripcion.Text = articulo.Descripcion;
                    txtImagen.Text = articulo.Imagen;
                    Utilidades.cargarImagen(pbxArticulo,articulo.Imagen);
                    txtPrecio.Text = articulo.Precio.ToString();
                    cboMarca.SelectedValue = articulo.Marca.Id;
                    cboCategoria.SelectedValue = articulo.Categoria.Id;
                }
            }
            catch (Exception ex)
            {
                File.AppendAllText("errores.log", DateTime.Now + Environment.NewLine + ex + Environment.NewLine + Environment.NewLine);
                MessageBox.Show("No se pudo cargar el formulario.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtImagen_Leave(object sender, EventArgs e)
        {
            Utilidades.cargarImagen(pbxArticulo, txtImagen.Text);
        }

        private void btnAgregarImagen_Click(object sender, EventArgs e)
        {
            archivo = new OpenFileDialog();
            archivo.Filter = "jpg|*.jpg;|png|*.png";


            if (archivo.ShowDialog() == DialogResult.OK)
            {
                txtImagen.Text = archivo.FileName;
                Utilidades.cargarImagen(pbxArticulo, archivo.FileName);
            }
        }

        
    }
 }

