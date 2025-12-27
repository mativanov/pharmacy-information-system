using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static II_deo_projekta_baze.DTOs;

namespace II_deo_projekta_baze.Forme
{
    public partial class ProdajnaJedinicaForma : Form
    {
        public ProdajnaJedinicaForma()
        {
            InitializeComponent();
        }

        private void ProdajnaJedinicaForma_Load(object sender, EventArgs e)
        {
            try
            {
                this.Text = "APOTEKARSKA USTANOVA - PRODAJNE JEDINICE";
                popuniPodacima();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Greška prilikom učitavanja forme: " + ex.Message);
            }
        }

        private void popuniPodacima()
        {
            try
            {
                listaProdajneJedinice.Items.Clear();
                List<ProdajnaJedinicaPregled> prodajneJedinice = DTOManager.vratiProdajneJedinicePregled();

                foreach (ProdajnaJedinicaPregled pj in prodajneJedinice)
                {
                    ListViewItem item = new ListViewItem(new string[] {
                        pj.Id.ToString(),
                        pj.Naziv,
                        pj.Tip,
                        pj.Adresa,
                        pj.Mesto,
                        pj.OdgovorniFarmaceut
                    });
                    item.Tag = pj;
                    listaProdajneJedinice.Items.Add(item);
                }

                listaProdajneJedinice.AutoResizeColumns(ColumnHeaderAutoResizeStyle.ColumnContent);
                listaProdajneJedinice.AutoResizeColumns(ColumnHeaderAutoResizeStyle.HeaderSize);

                listaProdajneJedinice.Refresh();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Greška prilikom popunjavanja podataka: " + ex.Message);
            }
        }

        private void btnDodaj_Click(object sender, EventArgs e)
        {
            ProdajnaJedinicaDetaljiForma detaljiFirma = new ProdajnaJedinicaDetaljiForma();
            detaljiFirma.ShowDialog();
            popuniPodacima();
        }

        private void btnIzmeni_Click(object sender, EventArgs e)
        {
            if (listaProdajneJedinice.SelectedItems.Count == 0)
            {
                MessageBox.Show("Izaberite prodajnu jedinicu koju želite da izmenite!");
                return;
            }

            ProdajnaJedinicaPregled izabrana = listaProdajneJedinice.SelectedItems[0].Tag as ProdajnaJedinicaPregled;
            ProdajnaJedinicaDetaljiForma detaljiFirma = new ProdajnaJedinicaDetaljiForma(izabrana);
            detaljiFirma.ShowDialog();
            popuniPodacima();
        }

        private void btnObrisi_Click(object sender, EventArgs e)
        {
            if (listaProdajneJedinice.SelectedItems.Count == 0)
            {
                MessageBox.Show("Izaberite prodajnu jedinicu koju želite da obrišete!");
                return;
            }

            ProdajnaJedinicaPregled izabrana = listaProdajneJedinice.SelectedItems[0].Tag as ProdajnaJedinicaPregled;

            string poruka = "Da li ste sigurni da želite da obrišete prodajnu jedinicu " + izabrana.Naziv + "?";
            string naslov = "Potvrda brisanja";
            DialogResult rezultat = MessageBox.Show(poruka, naslov, MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (rezultat == DialogResult.Yes)
            {
                bool uspeh = DTOManager.obrisiProdajnuJedinicu(izabrana.Id);
                if (uspeh)
                {
                    MessageBox.Show("Prodajna jedinica je uspešno obrisana!");
                    popuniPodacima();
                }
                else
                {
                    MessageBox.Show("Greška prilikom brisanja prodajne jedinice!");
                }
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}