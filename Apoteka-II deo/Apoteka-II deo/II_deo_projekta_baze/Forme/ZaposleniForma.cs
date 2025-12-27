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
    public partial class ZaposleniForma : Form
    {
        public ZaposleniForma()
        {
            InitializeComponent();
        }

        private void ZaposleniForma_Load(object sender, EventArgs e)
        {
            try
            {
                this.Text = "APOTEKARSKA USTANOVA - ZAPOSLENI";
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
                listaZaposleni.Items.Clear();
                List<ZaposleniPregled> zaposleni = DTOManager.vratiZaposlenePregled();

                foreach (ZaposleniPregled z in zaposleni)
                {
                    ListViewItem item = new ListViewItem(new string[] {
                        z.MaticniBroj,
                        z.Ime,
                        z.Prezime,
                        z.DatumRodjenja.ToString("dd.MM.yyyy"),
                        z.Telefon ?? "",
                        z.Adresa ?? "",
                        z.DatumZaposlenja.ToString("dd.MM.yyyy"),
                        z.TipPosla
                    });
                    item.Tag = z;
                    listaZaposleni.Items.Add(item);
                }
                listaZaposleni.AutoResizeColumns(ColumnHeaderAutoResizeStyle.ColumnContent);
                listaZaposleni.AutoResizeColumns(ColumnHeaderAutoResizeStyle.HeaderSize);
                listaZaposleni.Refresh();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Greška prilikom popunjavanja podataka: " + ex.Message);
            }
        }

        private void btnDodaj_Click(object sender, EventArgs e)
        {
            ZaposleniDetaljiForma detaljiFirma = new ZaposleniDetaljiForma();
            detaljiFirma.ShowDialog();
            popuniPodacima();
        }

        private void btnIzmeni_Click(object sender, EventArgs e)
        {
            try
            {
                if (listaZaposleni.SelectedItems.Count == 0)
                {
                    MessageBox.Show("Izaberite zaposlenog koga želite da izmenite!");
                    return;
                }

                ZaposleniPregled izabrani = listaZaposleni.SelectedItems[0].Tag as ZaposleniPregled;
                if (izabrani == null)
                {
                    MessageBox.Show("Greška: Nije moguće učitati podatke o izabranom zaposlenom!");
                    return;
                }

                ZaposleniDetaljiForma detaljiFirma = new ZaposleniDetaljiForma(izabrani);
                if (detaljiFirma.ShowDialog() == DialogResult.OK)
                {
                    popuniPodacima();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Greška pri izmeni zaposlenog:\n\n" + ex.Message);
            }
        }

        private void btnObrisi_Click(object sender, EventArgs e)
        {
            try
            {
                if (listaZaposleni.SelectedItems.Count == 0)
                {
                    MessageBox.Show("Izaberite zaposlenog koga želite da obrišete!");
                    return;
                }

                ZaposleniPregled izabrani = listaZaposleni.SelectedItems[0].Tag as ZaposleniPregled;
                if (izabrani == null)
                {
                    MessageBox.Show("Greška: Nije moguće učitati podatke o izabranom zaposlenom!");
                    return;
                }

                string poruka = "Da li ste sigurni da želite da obrišete zaposlenog " + izabrani.ImeIPrezime + "?";
                string naslov = "Potvrda brisanja";
                DialogResult rezultat = MessageBox.Show(poruka, naslov, MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (rezultat == DialogResult.Yes)
                {
                    bool uspeh = DTOManager.obrisiZaposlenog(izabrani.MaticniBroj);
                    if (uspeh)
                    {
                        MessageBox.Show("Zaposleni je uspešno obrisan!");
                        popuniPodacima();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Greška pri brisanju zaposlenog:\n\n" + ex.Message);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}