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
using dominio;
using Negocio;

namespace Presentacion
{
    public partial class frmArticulo : Form
    {
        private List<Articulo> listaArticulo;
        public frmArticulo()
        {
            InitializeComponent();
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            frmAltaArticulo nuevoArticulo = new frmAltaArticulo();
            nuevoArticulo.ShowDialog();
            cargar();
        }

        private void frmArticulo_Load(object sender, EventArgs e)
        {
            cargar();
            cboCampo.Items.Add("Marca");
            cboCampo.Items.Add("Nombre");
            cboCampo.Items.Add("Categoria");
            cboCampo.Items.Add("Precio");
            
            dgvArticulos.EnableHeadersVisualStyles = false;

            
            
        }
        private void cargar()
        {
            ArticuloNegocio negocio = new ArticuloNegocio();
            try
            {
                listaArticulo = negocio.listar();
                dgvArticulos.DataSource = listaArticulo;
               
                ocultarColumnas();
               
                if (listaArticulo.Count > 0)
                {
                    Utilidades.cargarImagen(pbxArticulo, listaArticulo[0].Imagen);
                }

            }
            
            
            catch (Exception ex)
            {
                File.AppendAllText("errores.log", DateTime.Now + Environment.NewLine + ex + Environment.NewLine + Environment.NewLine);
                MessageBox.Show("No se pudieron cargar los artículos.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        
        }
        private void ocultarColumnas()
        {
            dgvArticulos.Columns["Imagen"].Visible = false;
            dgvArticulos.Columns["Descripcion"].Visible = false;
            dgvArticulos.Columns["Id"].Visible = false;
        }

        private void dgvArticulos_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvArticulos.CurrentRow != null)
            {
                Articulo seleccionado = (Articulo)dgvArticulos.CurrentRow.DataBoundItem;
                
                
                Utilidades.cargarImagen(pbxArticulo, seleccionado.Imagen);
            }
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {

            if (dgvArticulos.CurrentRow == null)
            {
                MessageBox.Show("Seleccioná un artículo de la lista");
                return;
            }
            Articulo seleccionado = (Articulo)dgvArticulos.CurrentRow.DataBoundItem;

                frmAltaArticulo modificar = new frmAltaArticulo(seleccionado);
                modificar.ShowDialog();
                cargar();
        }
        
      
        private bool validarFiltro()
        {
            if(cboCampo.SelectedIndex < 0)
            {
                MessageBox.Show("Por favor seleccione el campo para buscar");
                return true;
            }
            if(cboCriterio.SelectedIndex < 0)
            {
                MessageBox.Show("Por favor seleccione el criterio para buscar");
                return true;
            }
            if(cboCampo.SelectedItem.ToString() == "Precio")
            {
                if (string.IsNullOrEmpty(txtFiltro.Text))
                {
                    MessageBox.Show("Tenes que cargar el campo numerico");
                    return true;
                }
                if (!(Utilidades.soloNumeros(txtFiltro.Text)))
                {
                    MessageBox.Show("Solo numeros por favor");
                    return true;
                }

            }
            return false;
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            ArticuloNegocio negocio = new ArticuloNegocio();
            try
            {
                if (string.IsNullOrEmpty(txtFiltro.Text))
                {
                    cargar();
                    return;
                }
                if (validarFiltro())
                    return;

                string campo = cboCampo.SelectedItem.ToString();
                string criterio = cboCriterio.SelectedItem.ToString();
                string filtro = txtFiltro.Text;
                dgvArticulos.DataSource = negocio.filtrar(campo, criterio, filtro);

            }
            catch (Exception ex)
            {
                File.AppendAllText("errores.log", DateTime.Now + Environment.NewLine + ex + Environment.NewLine + Environment.NewLine);
                MessageBox.Show("No se pudo realizar la búsqueda. Verificá los datos ingresados.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cboCampo_SelectedIndexChanged(object sender, EventArgs e)
        {
            string opcion = cboCampo.SelectedItem.ToString();
            if (opcion == "Precio")
            {
                cboCriterio.Items.Clear();
                cboCriterio.Items.Add("Mayor a");
                cboCriterio.Items.Add("Menor a");
                cboCriterio.Items.Add("Igual a");
            }
            else
            {
                cboCriterio.Items.Clear();
                cboCriterio.Items.Add("Comienza con");
                cboCriterio.Items.Add("Termina con");
                cboCriterio.Items.Add("Contiene");
            }
        }

        private void btnDetalle_Click(object sender, EventArgs e)
        {

            if (dgvArticulos.CurrentRow == null)
            {
                MessageBox.Show("Seleccioná un artículo de la lista");
                return;
            }
            Articulo seleccionado = (Articulo)dgvArticulos.CurrentRow.DataBoundItem;
            frmAltaArticulo detalle = new frmAltaArticulo(seleccionado);

            detalle.configurarDetalle();

            detalle.ShowDialog();

       
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            ArticuloNegocio negocio = new ArticuloNegocio();

            if (dgvArticulos.CurrentRow == null)
            {
                MessageBox.Show("Seleccioná un artículo de la lista");
                return;
            }
            Articulo seleccionado = (Articulo)dgvArticulos.CurrentRow.DataBoundItem;

            try
            {
                DialogResult respuesta = MessageBox.Show("Seguro que queres eliminar este articulo?", "Eliminado", MessageBoxButtons.YesNo, MessageBoxIcon.Warning); ;
                if (respuesta == DialogResult.Yes)
                {

                    negocio.eliminar(seleccionado.Id);

                    cargar();

                }
            }
            catch (Exception ex)
            {
                File.AppendAllText("errores.log", DateTime.Now + Environment.NewLine + ex + Environment.NewLine + Environment.NewLine);
                MessageBox.Show("No se pudo eliminar el articulo.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
