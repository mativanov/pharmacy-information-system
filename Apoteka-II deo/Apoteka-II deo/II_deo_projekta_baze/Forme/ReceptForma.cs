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
    public partial class ReceptForma : Form
    {
        public ReceptForma()
        {
            InitializeComponent();
        }

        private void ReceptForma_Load(object sender, EventArgs e)
        {
            try
            {
                this.Text = "APOTEKARSKA USTANOVA - RECEPTI";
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
                listaRecepti.Items.Clear();
                List<ReceptPregled> recepti = DTOManager.vratiReceptePregled();

                foreach (ReceptPregled recept in recepti)
                {
                    ListViewItem item = new ListViewItem(new string[] {
                        recept.SerijskiBroj,
                        recept.DatumIzdavanja.ToString("dd.MM.yyyy"),
                        recept.SifraLekara,
                        recept.StatusRecepta,
                        recept.NazivApoteke
                    });
                    item.Tag = recept;
                    listaRecepti.Items.Add(item);
                }
                listaRecepti.AutoResizeColumns(ColumnHeaderAutoResizeStyle.ColumnContent);
                listaRecepti.AutoResizeColumns(ColumnHeaderAutoResizeStyle.HeaderSize);
                listaRecepti.Refresh();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Greška prilikom popunjavanja podataka: " + ex.Message);
            }
        }

        private void btnDodaj_Click(object sender, EventArgs e)
        {
            ReceptDetaljiForma detaljiFirma = new ReceptDetaljiForma();
            detaljiFirma.ShowDialog();
            popuniPodacima();
        }

        private void btnIzmeni_Click(object sender, EventArgs e)
        {
            if (listaRecepti.SelectedItems.Count == 0)
            {
                MessageBox.Show("Izaberite recept koji želite da izmenite!");
                return;
            }

            ReceptPregled izabrani = listaRecepti.SelectedItems[0].Tag as ReceptPregled;
            ReceptDetaljiForma detaljiFirma = new ReceptDetaljiForma(izabrani);
            detaljiFirma.ShowDialog();
            popuniPodacima();
        }

        private void btnObrisi_Click(object sender, EventArgs e)
        {
            if (listaRecepti.SelectedItems.Count == 0)
            {
                MessageBox.Show("Izaberite recept koji želite da obrišete!");
                return;
            }

            ReceptPregled izabrani = listaRecepti.SelectedItems[0].Tag as ReceptPregled;

            string poruka = "Da li ste sigurni da želite da obrišete recept br. " + izabrani.SerijskiBroj + "?";
            string naslov = "Potvrda brisanja";
            DialogResult rezultat = MessageBox.Show(poruka, naslov, MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (rezultat == DialogResult.Yes)
            {
                bool uspeh = DTOManager.obrisiRecept(izabrani.SerijskiBroj);
                if (uspeh)
                {
                    MessageBox.Show("Recept je uspešno obrisan!");
                    popuniPodacima();
                }
                else
                {
                    MessageBox.Show("Greška prilikom brisanja recepta!");
                }
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}