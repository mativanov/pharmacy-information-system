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
    public partial class ReceptDetaljiForma : Form
    {
        public ReceptBasic Recept { get; set; }

        public ReceptDetaljiForma()
        {
            InitializeComponent();
            Recept = new ReceptBasic();
        }

        public ReceptDetaljiForma(ReceptPregled recept)
        {
            InitializeComponent();
            Recept = DTOManager.vratiRecept(recept.SerijskiBroj);
            if (Recept == null)
            {
                Recept = new ReceptBasic();
                Recept.Serijski_broj = recept.SerijskiBroj;
                Recept.Datum = recept.DatumIzdavanja;
                Recept.Status = recept.StatusRecepta;
                Recept.SifraLekara = recept.SifraLekara;
            }
        }

        private void ReceptDetaljiForma_Load(object sender, EventArgs e)
        {
            UcitajProdajneJedinice();

            if (!string.IsNullOrEmpty(Recept.Serijski_broj))
            {
                txtSerijskiBroj.Text = Recept.Serijski_broj;
                dtpDatum.Value = Recept.Datum;
                txtStatus.Text = Recept.Status;
                txtSifraLekara.Text = Recept.SifraLekara;

                if (Recept.ProdajnaJedinicaId != 0)
                {
                    for (int i = 0; i < cmbProdajnaJedinica.Items.Count; i++)
                    {
                        var item = (ProdajnaJedinicaPregled)cmbProdajnaJedinica.Items[i];
                        if (item.Id == Recept.ProdajnaJedinicaId)
                        {
                            cmbProdajnaJedinica.SelectedIndex = i;
                            break;
                        }
                    }
                }

                txtSerijskiBroj.Enabled = false;
                btnSacuvaj.Text = "Izmeni";
                this.Text = "Izmena recepta";
            }
            else
            {
                dtpDatum.Value = DateTime.Now;
                btnSacuvaj.Text = "Dodaj";
                this.Text = "Dodavanje recepta";
            }
        }

        private void UcitajProdajneJedinice()
        {
            try
            {
                List<ProdajnaJedinicaPregled> prodajneJedinice = DTOManager.vratiProdajneJedinicePregled();
                cmbProdajnaJedinica.Items.Clear();

                foreach (var pj in prodajneJedinice)
                {
                    cmbProdajnaJedinica.Items.Add(pj);
                }

                cmbProdajnaJedinica.DisplayMember = "Naziv";
                cmbProdajnaJedinica.ValueMember = "Id";

                if (cmbProdajnaJedinica.Items.Count > 0)
                {
                    cmbProdajnaJedinica.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Greška pri učitavanju prodajnih jedinica: " + ex.Message);
            }
        }

        private void btnSacuvaj_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtSerijskiBroj.Text) ||
                    string.IsNullOrWhiteSpace(txtStatus.Text) ||
                    string.IsNullOrWhiteSpace(txtSifraLekara.Text) ||
                    cmbProdajnaJedinica.SelectedItem == null)
                {
                    MessageBox.Show("Sva obavezna polja moraju biti popunjena!");
                    return;
                }

                Recept.Serijski_broj = txtSerijskiBroj.Text.Trim();
                Recept.Datum = dtpDatum.Value;
                Recept.Status = txtStatus.Text.Trim();
                Recept.SifraLekara = txtSifraLekara.Text.Trim();

                var izabranaPJ = (ProdajnaJedinicaPregled)cmbProdajnaJedinica.SelectedItem;
                Recept.ProdajnaJedinicaId = izabranaPJ.Id;

                if (DTOManager.sacuvajRecept(Recept))
                {
                    MessageBox.Show("Recept je uspešno sačuvan!");
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Greška pri čuvanju recepta!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Greška: " + ex.Message);
            }
        }

        private void btnOtkazi_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}