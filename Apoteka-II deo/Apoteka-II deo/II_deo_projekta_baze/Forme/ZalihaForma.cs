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
    public partial class ZalihaForma : Form
    {
        public ZalihaForma()
        {
            InitializeComponent();
        }

        private void ZalihaForma_Load(object sender, EventArgs e)
        {
            try
            {
                this.Text = "APOTEKARSKA USTANOVA - ZALIHE";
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
                listaZalihe.Items.Clear();
                List<ZalihaPregled> zalihe = DTOManager.vratiZalihePregled();

                foreach (ZalihaPregled zaliha in zalihe)
                {
                    ListViewItem item = new ListViewItem(new string[] {
                        zaliha.Id.ToString(),
                        zaliha.LekNaziv,
                        zaliha.ProdajnaJedinicaNaziv,
                        zaliha.Kolicina.ToString(),
                        zaliha.DatumIsporuke.ToString("dd.MM.yyyy"),
                        zaliha.DatumIsteka.ToString("dd.MM.yyyy")
                    });
                    item.Tag = zaliha;
                    listaZalihe.Items.Add(item);
                }
                listaZalihe.AutoResizeColumns(ColumnHeaderAutoResizeStyle.ColumnContent);
                listaZalihe.AutoResizeColumns(ColumnHeaderAutoResizeStyle.HeaderSize);
                listaZalihe.Refresh();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Greška prilikom popunjavanja podataka: " + ex.Message);
            }
        }

        private void btnDodaj_Click(object sender, EventArgs e)
        {
            ZalihaDetaljiForma detaljiFirma = new ZalihaDetaljiForma();
            detaljiFirma.ShowDialog();
            popuniPodacima();
        }

        private void btnIzmeni_Click(object sender, EventArgs e)
        {
            if (listaZalihe.SelectedItems.Count == 0)
            {
                MessageBox.Show("Izaberite zalihu koju želite da izmenite!");
                return;
            }

            ZalihaPregled izabrani = listaZalihe.SelectedItems[0].Tag as ZalihaPregled;
            ZalihaDetaljiForma detaljiFirma = new ZalihaDetaljiForma(izabrani);
            detaljiFirma.ShowDialog();
            popuniPodacima();
        }

        private void btnObrisi_Click(object sender, EventArgs e)
        {
            if (listaZalihe.SelectedItems.Count == 0)
            {
                MessageBox.Show("Izaberite zalihu koju želite da obrišete!");
                return;
            }

            ZalihaPregled izabrani = listaZalihe.SelectedItems[0].Tag as ZalihaPregled;

            string poruka = "Da li ste sigurni da želite da obrišete zalihu br. " + izabrani.Id + "?";
            string naslov = "Potvrda brisanja";
            DialogResult rezultat = MessageBox.Show(poruka, naslov, MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (rezultat == DialogResult.Yes)
            {
                bool uspeh = DTOManager.obrisiZalihu(izabrani.Id);
                if (uspeh)
                {
                    MessageBox.Show("Zaliha je uspešno obrisana!");
                    popuniPodacima();
                }
                else
                {
                    MessageBox.Show("Greška prilikom brisanja zalihe!");
                }
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}