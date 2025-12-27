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
    public partial class LekDetaljiForma : Form
    {
        public LekBasic Lek { get; set; }

        public LekDetaljiForma()
        {
            InitializeComponent();
            Lek = new LekBasic();
        }

        public LekDetaljiForma(LekPregled lek)
        {
            InitializeComponent();
            Lek = DTOManager.vratiLek(lek.KomercijaliNaziv);
        }

        private void LekDetaljiForma_Load(object sender, EventArgs e)
        {
            UcitajProizvodjace();

            if (!string.IsNullOrEmpty(Lek.KomercijaliNaziv))
            {
                txtKomercijaliNaziv.Text = Lek.KomercijaliNaziv;
                txtHemijskiNaziv.Text = Lek.HemijskiNaziv;
                txtDejstvo.Text = Lek.Dejstvo;

                if (Lek.ProizvodjacId != 0)
                {
                    for (int i = 0; i < cmbProizvodjac.Items.Count; i++)
                    {
                        var proizvodjac = (ProizvodjacPregled)cmbProizvodjac.Items[i];
                        if (proizvodjac.Id == Lek.ProizvodjacId)
                        {
                            cmbProizvodjac.SelectedIndex = i;
                            break;
                        }
                    }
                }

                txtKomercijaliNaziv.Enabled = false;
                btnSacuvaj.Text = "Izmeni";
                this.Text = "Izmena leka";
            }
            else
            {
                btnSacuvaj.Text = "Dodaj";
                this.Text = "Dodavanje leka";
            }
        }

        private void UcitajProizvodjace()
        {
            try
            {
                List<ProizvodjacPregled> proizvodjaci = DTOManager.vratiProizvodjacePregled();
                cmbProizvodjac.Items.Clear();

                foreach (var proizvodjac in proizvodjaci)
                {
                    cmbProizvodjac.Items.Add(proizvodjac);
                }

                cmbProizvodjac.DisplayMember = "Zemlja";
                cmbProizvodjac.ValueMember = "Id";

                if (cmbProizvodjac.Items.Count > 0)
                {
                    cmbProizvodjac.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Greška pri učitavanju proizvođača: " + ex.Message);
            }
        }

        private void btnSacuvaj_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtKomercijaliNaziv.Text) ||
                    string.IsNullOrWhiteSpace(txtHemijskiNaziv.Text) ||
                    cmbProizvodjac.SelectedItem == null)
                {
                    MessageBox.Show("Sva obavezna polja moraju biti popunjena!");
                    return;
                }

                Lek.KomercijaliNaziv = txtKomercijaliNaziv.Text.Trim();
                Lek.HemijskiNaziv = txtHemijskiNaziv.Text.Trim();
                Lek.Dejstvo = txtDejstvo.Text.Trim();

                var izabraniProizvodjac = (ProizvodjacPregled)cmbProizvodjac.SelectedItem;
                Lek.ProizvodjacId = izabraniProizvodjac.Id;

                bool uspeh = DTOManager.sacuvajLek(Lek);

                if (uspeh)
                {
                    MessageBox.Show("Lek je uspešno sačuvan!");
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Greška prilikom čuvanja leka!");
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