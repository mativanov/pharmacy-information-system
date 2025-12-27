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
    public partial class LekForma : Form
    {
        public LekForma()
        {
            InitializeComponent();
        }

        private void LekForma_Load(object sender, EventArgs e)
        {
            try
            {
                this.Text = "APOTEKARSKA USTANOVA - LEKOVI";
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
                listaLekovi.Items.Clear();
                List<LekPregled> lekovi = DTOManager.vratiLekovePregled();

                foreach (LekPregled lek in lekovi)
                {
                    ListViewItem item = new ListViewItem(new string[] {
                        lek.KomercijaliNaziv,
                        lek.HemijskiNaziv,
                        lek.Dejstvo,
                        lek.Proizvodjac
                    });
                    item.Tag = lek;
                    listaLekovi.Items.Add(item);
                }
                listaLekovi.AutoResizeColumns(ColumnHeaderAutoResizeStyle.ColumnContent);
                listaLekovi.AutoResizeColumns(ColumnHeaderAutoResizeStyle.HeaderSize);
                listaLekovi.Refresh();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Greška prilikom popunjavanja podataka: " + ex.Message);
            }
        }

        private void btnDodaj_Click(object sender, EventArgs e)
        {
            LekDetaljiForma detaljiFirma = new LekDetaljiForma();
            detaljiFirma.ShowDialog();
            popuniPodacima();
        }

        private void btnIzmeni_Click(object sender, EventArgs e)
        {
            if (listaLekovi.SelectedItems.Count == 0)
            {
                MessageBox.Show("Izaberite lek koji želite da izmenite!");
                return;
            }

            LekPregled izabrani = listaLekovi.SelectedItems[0].Tag as LekPregled;
            LekDetaljiForma detaljiFirma = new LekDetaljiForma(izabrani);
            detaljiFirma.ShowDialog();
            popuniPodacima();
        }

        private void btnObrisi_Click(object sender, EventArgs e)
        {
            if (listaLekovi.SelectedItems.Count == 0)
            {
                MessageBox.Show("Izaberite lek koji želite da obrišete!");
                return;
            }

            LekPregled izabrani = listaLekovi.SelectedItems[0].Tag as LekPregled;

            string poruka = "Da li ste sigurni da želite da obrišete lek " + izabrani.KomercijaliNaziv + "?";
            string naslov = "Potvrda brisanja";
            DialogResult rezultat = MessageBox.Show(poruka, naslov, MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (rezultat == DialogResult.Yes)
            {
                bool uspeh = DTOManager.obrisiLek(izabrani.KomercijaliNaziv);
                if (uspeh)
                {
                    MessageBox.Show("Lek je uspešno obrisan!");
                    popuniPodacima();
                }
                else
                {
                    MessageBox.Show("Greška prilikom brisanja leka!");
                }
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}