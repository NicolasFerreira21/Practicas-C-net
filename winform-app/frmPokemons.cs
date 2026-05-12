using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Net.Mime.MediaTypeNames;
using dominio;
using negocio;

namespace winform_app
{
    public partial class frmPokemons : Form
    {
        private List<Pokemon> ListaPokemon;
        public frmPokemons()
        {
            InitializeComponent();
        }

        private void frmPokemons_Load(object sender, EventArgs e)
        {
            PokemonNegocio negocio = new PokemonNegocio();
            try
            {
                ListaPokemon = negocio.listar();
                dgvPokemons.DataSource = ListaPokemon;
                dgvPokemons.Columns["UrlImagen"].Visible = false;
                pbxPokemon.Load(ListaPokemon[0].UrlImagen);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void dgvPokemons_SelectionChanged(object sender, EventArgs e)
        {
                Pokemon elegido = (Pokemon)dgvPokemons.CurrentRow.DataBoundItem;
                cargarImagen(elegido.UrlImagen);
         }
        private void cargarImagen(String imagen)
        {
            try
            {
                pbxPokemon.Load(imagen);
            }
            catch(Exception ex){
                pbxPokemon.Load("https://nftcalendar.io/storage/uploads/2022/02/21/image-not-found_0221202211372462137974b6c1a.png");
             }
         }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            FrmAltaPokemon alta = new FrmAltaPokemon();
            alta.ShowDialog();

        }
    }
}
