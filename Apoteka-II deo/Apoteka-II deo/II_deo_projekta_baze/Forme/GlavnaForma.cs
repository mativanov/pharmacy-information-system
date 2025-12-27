using II_deo_projekta_baze.Forme;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace II_deo_projekta_baze
{
    public partial class GlavnaForma : Form
    {
        public GlavnaForma()
        {
            InitializeComponent();
        }
        private void btnProdajneJedinice_Click(object sender, EventArgs e)
        {
            ProdajnaJedinicaForma formaProdajnaJedinica = new ProdajnaJedinicaForma();
            formaProdajnaJedinica.ShowDialog();
        }
        private void btnZaposleni_Click(object sender, EventArgs e)
        {
            ZaposleniForma zaposleniForma = new ZaposleniForma();
            zaposleniForma.ShowDialog();
        }
        private void btnLekovi_Click(object sender, EventArgs e)
        {
            LekForma formaLek = new LekForma();
            formaLek.ShowDialog();
        }
        private void btnRecepti_Click(object sender, EventArgs e)
        {
            ReceptForma formaRecept = new ReceptForma();
            formaRecept.ShowDialog();
        }
        private void btnZalihe_Click(object sender, EventArgs e)
        {
            ZalihaForma formaZaliha = new ZalihaForma();
            formaZaliha.ShowDialog();
        }
        private void label1_Click(object sender, EventArgs e)
        {

        }
        private void GlavnaForma_Load(object sender, EventArgs e)
        {

        }
    }
}
