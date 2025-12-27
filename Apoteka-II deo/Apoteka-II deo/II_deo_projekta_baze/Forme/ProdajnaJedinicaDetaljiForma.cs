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
    public partial class ProdajnaJedinicaDetaljiForma : Form
    {
        public ProdajnaJedinicaBasic ProdajnaJedinica { get; set; }

        public ProdajnaJedinicaDetaljiForma()
        {
            InitializeComponent();
            ProdajnaJedinica = new ProdajnaJedinicaBasic();
        }

        public ProdajnaJedinicaDetaljiForma(ProdajnaJedinicaPregled prodajnaJedinica)
        {
            InitializeComponent();
            ProdajnaJedinica = DTOManager.vratiProdajnuJedinicu(prodajnaJedinica.Id);
        }

        private void ProdajnaJedinicaDetaljiForma_Load(object sender, EventArgs e)
        {
            UcitajFarmaceute();

            if (ProdajnaJedinica.Id != 0)
            {
                txtId.Text = ProdajnaJedinica.Id.ToString();
                txtNaziv.Text = ProdajnaJedinica.Naziv;
                txtTip.Text = ProdajnaJedinica.Tip;
                txtAdresa.Text = ProdajnaJedinica.Adresa;
                txtMesto.Text = ProdajnaJedinica.Mesto;
                txtPostanskiBroj.Text = ProdajnaJedinica.PostanskiBroj;

                if (!string.IsNullOrEmpty(ProdajnaJedinica.MaticniBrojFarmaceuta))
                {
                    for (int i = 0; i < cmbOdgovorniFarmaceut.Items.Count; i++)
                    {
                        var farmaceut = (FarmaceutPregled)cmbOdgovorniFarmaceut.Items[i];
                        if (farmaceut.MaticniBroj == ProdajnaJedinica.MaticniBrojFarmaceuta)
                        {
                            cmbOdgovorniFarmaceut.SelectedIndex = i;
                            break;
                        }
                    }
                }

                txtId.Enabled = false;
                btnSacuvaj.Text = "Izmeni";
                this.Text = "Izmena prodajne jedinice";
            }
            else
            {
                txtId.Enabled = false;
                txtId.Text = "Auto-generiöe se";
                btnSacuvaj.Text = "Dodaj";
                this.Text = "Dodavanje prodajne jedinice";
            }
        }

        private void UcitajFarmaceute()
        {
            try
            {
                List<FarmaceutPregled> farmaceuti = DTOManager.vratiFarmaceutePregled();
                cmbOdgovorniFarmaceut.Items.Clear();

                foreach (var farmaceut in farmaceuti)
                {
                    cmbOdgovorniFarmaceut.Items.Add(farmaceut);
                }

                cmbOdgovorniFarmaceut.DisplayMember = "ImeIPrezime";
                cmbOdgovorniFarmaceut.ValueMember = "MaticniBroj";

                if (cmbOdgovorniFarmaceut.Items.Count > 0)
                {
                    cmbOdgovorniFarmaceut.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Greöka pri u?çitavanju farmaceuta: " + ex.Message);
            }
        }

        private void btnSacuvaj_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtNaziv.Text) ||
                    string.IsNullOrWhiteSpace(txtTip.Text) ||
                    string.IsNullOrWhiteSpace(txtAdresa.Text) ||
                    string.IsNullOrWhiteSpace(txtMesto.Text) ||
                    string.IsNullOrWhiteSpace(txtPostanskiBroj.Text) ||
                    cmbOdgovorniFarmaceut.SelectedItem == null)
                {
                    MessageBox.Show("Sva obavezna polja moraju biti popunjena!");
                    return;
                }

                ProdajnaJedinica.Naziv = txtNaziv.Text.Trim();
                ProdajnaJedinica.Tip = txtTip.Text.Trim();
                ProdajnaJedinica.Mesto = txtMesto.Text.Trim();
                ProdajnaJedinica.PostanskiBroj = txtPostanskiBroj.Text.Trim();

                string punaAdresa = txtAdresa.Text.Trim();
                string[] adresaParts = punaAdresa.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                if (adresaParts.Length >= 2)
                {
                    ProdajnaJedinica.Ulica = string.Join(" ", adresaParts.Take(adresaParts.Length - 1));
                    ProdajnaJedinica.Broj = adresaParts.Last();
                }
                else
                {
                    ProdajnaJedinica.Ulica = punaAdresa;
                    ProdajnaJedinica.Broj = string.Empty;
                }

                ProdajnaJedinica.Adresa = punaAdresa;

                if (string.IsNullOrWhiteSpace(ProdajnaJedinica.Broj))
                {
                    MessageBox.Show("Adresa mora sadrûati i broj (npr. 'Knez Mihailova 12').", "Greöka", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var izabraniFarmaceut = (FarmaceutPregled)cmbOdgovorniFarmaceut.SelectedItem;
                ProdajnaJedinica.MaticniBrojFarmaceuta = izabraniFarmaceut.MaticniBroj;

                bool uspeh = DTOManager.sacuvajProdajnuJedinicu(ProdajnaJedinica);

                if (uspeh)
                {
                    MessageBox.Show("Prodajna jedinica je uspeöno sa?uvana!");
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Greöka prilikom ?çuvanja prodajne jedinice!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Greöka: " + ex.Message); 
            }
        }

        private void btnOtkazi_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}


