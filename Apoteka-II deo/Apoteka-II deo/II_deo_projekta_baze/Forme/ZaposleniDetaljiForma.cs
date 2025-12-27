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
    public partial class ZaposleniDetaljiForma : Form
    {
        public ZaposleniBasic Zaposleni { get; set; }

        public ZaposleniDetaljiForma()
        {
            InitializeComponent();
            Zaposleni = new ZaposleniBasic();
        }

        public ZaposleniDetaljiForma(ZaposleniPregled zaposleni)
        {
            InitializeComponent();
            Zaposleni = DTOManager.vratiZaposlenog(zaposleni.MaticniBroj);
        }

        private void ZaposleniDetaljiForma_Load(object sender, EventArgs e)
        {
            PopuniTipovePosla();
            cmbTipPosla.SelectedIndex = -1;

            if (!string.IsNullOrEmpty(Zaposleni.MaticniBroj))
            {
                txtMaticniBroj.Text = Zaposleni.MaticniBroj;
                txtIme.Text = Zaposleni.Ime;
                txtPrezime.Text = Zaposleni.Prezime;
                dtpDatumRodjenja.Value = Zaposleni.DatumRodjenja;
                txtTelefon.Text = Zaposleni.Telefon;
                txtAdresa.Text = Zaposleni.Adresa;
                dtpDatumZaposlenja.Value = Zaposleni.DatumZaposlenja;
                var tipPosla = Zaposleni.TipPosla;
                if (!string.IsNullOrWhiteSpace(tipPosla))
                {
                    var matchingTip = cmbTipPosla.Items.Cast<string>().FirstOrDefault(x => string.Equals(x, tipPosla, StringComparison.OrdinalIgnoreCase));
                    if (matchingTip != null)
                    {
                        cmbTipPosla.SelectedItem = matchingTip;
                    }
                    else
                    {
                        cmbTipPosla.Items.Add(tipPosla);
                        cmbTipPosla.SelectedItem = tipPosla;
                    }
                }
                else
                {
                    cmbTipPosla.SelectedIndex = -1;
                }
                txtMaticniBroj.Enabled = false;
                btnSacuvaj.Text = "Izmeni";
                this.Text = "Izmena zaposlenog";
            }
            else
            {
                dtpDatumRodjenja.Value = DateTime.Now.AddYears(-30);
                dtpDatumZaposlenja.Value = DateTime.Now;
                btnSacuvaj.Text = "Dodaj";
                this.Text = "Dodavanje zaposlenog";
            }
        }

        private void PopuniTipovePosla()
        {
            cmbTipPosla.Items.Clear();
            foreach (var tip in DTOManager.VratiDozvoljeneTipovePosla())
            {
                cmbTipPosla.Items.Add(tip);
            }
        }

        private void btnSacuvaj_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtMaticniBroj.Text) ||
                    string.IsNullOrWhiteSpace(txtIme.Text) ||
                    string.IsNullOrWhiteSpace(txtPrezime.Text) ||
                    cmbTipPosla.SelectedItem == null)
                {
                    MessageBox.Show("Sva obavezna polja moraju biti popunjena!");
                    return;
                }

                Zaposleni.MaticniBroj = txtMaticniBroj.Text.Trim();
                Zaposleni.Ime = txtIme.Text.Trim();
                Zaposleni.Prezime = txtPrezime.Text.Trim();
                Zaposleni.DatumRodjenja = dtpDatumRodjenja.Value;
                Zaposleni.Telefon = string.IsNullOrWhiteSpace(txtTelefon.Text) ? null : txtTelefon.Text.Trim();
                Zaposleni.Adresa = string.IsNullOrWhiteSpace(txtAdresa.Text) ? null : txtAdresa.Text.Trim();
                Zaposleni.DatumZaposlenja = dtpDatumZaposlenja.Value;
                Zaposleni.TipPosla = cmbTipPosla.SelectedItem as string;

                bool uspeh = DTOManager.sacuvajZaposlenog(Zaposleni);

                if (uspeh)
                {
                    MessageBox.Show("Zaposleni je uspešno sačuvan!");
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Greška prilikom čuvanja zaposlenog!");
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











