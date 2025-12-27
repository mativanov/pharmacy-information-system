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
    public partial class ZalihaDetaljiForma : Form
    {
        public ZalihaBasic Zaliha { get; set; }

        public ZalihaDetaljiForma()
        {
            InitializeComponent();
            Zaliha = new ZalihaBasic();
        }

        public ZalihaDetaljiForma(ZalihaPregled zaliha)
        {
            InitializeComponent();
            Zaliha = DTOManager.vratiZalihu(zaliha.Id);
        }

        private void ZalihaDetaljiForma_Load(object sender, EventArgs e)
        {
            UcitajLekove();
            UcitajProdajneJedinice();
            UcitajMagacionere();

            if (Zaliha.Id != 0)
            {
                for (int i = 0; i < cmbLek.Items.Count; i++)
                {
                    var lek = (LekPregled)cmbLek.Items[i];
                    if (lek.KomercijaliNaziv == Zaliha.KomercijalniNazivLeka)
                    {
                        cmbLek.SelectedIndex = i;
                        break;
                    }
                }

                for (int i = 0; i < cmbProdajnaJedinica.Items.Count; i++)
                {
                    var pj = (ProdajnaJedinicaPregled)cmbProdajnaJedinica.Items[i];
                    if (pj.Id == Zaliha.ProdajnaJedinicaId)
                    {
                        cmbProdajnaJedinica.SelectedIndex = i;
                        break;
                    }
                }

                if (!string.IsNullOrEmpty(Zaliha.MaticniBrojMagacionera))
                {
                    for (int i = 0; i < cmbMagacioner.Items.Count; i++)
                    {
                        var mag = (ZaposleniPregled)cmbMagacioner.Items[i];
                        if (mag.MaticniBroj == Zaliha.MaticniBrojMagacionera)
                        {
                            cmbMagacioner.SelectedIndex = i;
                            break;
                        }
                    }
                }

                numKolicina.Value = Zaliha.KolicinaNaStanju;
                dtpDatumIsporuke.Value = Zaliha.DatumPoslednjeIsporuke.HasValue ? Zaliha.DatumPoslednjeIsporuke.Value : DateTime.Now;

                btnSacuvaj.Text = "Izmeni";
                this.Text = "Izmena zalihe";
            }
            else
            {
                dtpDatumIsporuke.Value = DateTime.Now;
                btnSacuvaj.Text = "Dodaj";
                this.Text = "Dodavanje zalihe";
            }
        }

        private void UcitajLekove()
        {
            try
            {
                List<LekPregled> lekovi = DTOManager.vratiLekovePregled();
                cmbLek.Items.Clear();
                foreach (var lek in lekovi)
                {
                    cmbLek.Items.Add(lek);
                }
                cmbLek.DisplayMember = "KomercijaliNaziv";
                cmbLek.ValueMember = "KomercijaliNaziv";
                if (cmbLek.Items.Count > 0) cmbLek.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Greška pri učitavanju lekova: " + ex.Message);
            }
        }

        private void UcitajProdajneJedinice()
        {
            try
            {
                List<ProdajnaJedinicaPregled> jedinice = DTOManager.vratiProdajneJedinicePregled();
                cmbProdajnaJedinica.Items.Clear();
                foreach (var pj in jedinice)
                {
                    cmbProdajnaJedinica.Items.Add(pj);
                }
                cmbProdajnaJedinica.DisplayMember = "Naziv";
                cmbProdajnaJedinica.ValueMember = "Id";
                if (cmbProdajnaJedinica.Items.Count > 0) cmbProdajnaJedinica.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Greška pri učitavanju prodajnih jedinica: " + ex.Message);
            }
        }

        private void UcitajMagacionere()
        {
            try
            {
                List<ZaposleniPregled> magacioneri = DTOManager.vratiMagacionerePregled();
                cmbMagacioner.Items.Clear();
                foreach (var mag in magacioneri)
                {
                    cmbMagacioner.Items.Add(mag);
                }
                cmbMagacioner.DisplayMember = "ImeIPrezime";
                cmbMagacioner.ValueMember = "MaticniBroj";
                if (cmbMagacioner.Items.Count > 0) cmbMagacioner.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Greška pri učitavanju magacionera: " + ex.Message);
            }
        }

        private void btnSacuvaj_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbLek.SelectedItem == null ||
                    cmbProdajnaJedinica.SelectedItem == null ||
                    cmbMagacioner.SelectedItem == null)
                {
                    MessageBox.Show("Sva polja moraju biti popunjena!");
                    return;
                }

                var izabraniLek = (LekPregled)cmbLek.SelectedItem;
                var izabranaPJ = (ProdajnaJedinicaPregled)cmbProdajnaJedinica.SelectedItem;
                var izabraniMag = (ZaposleniPregled)cmbMagacioner.SelectedItem;

                Zaliha.KomercijalniNazivLeka = izabraniLek.KomercijaliNaziv;
                Zaliha.ProdajnaJedinicaId = izabranaPJ.Id;
                Zaliha.MaticniBrojMagacionera = izabraniMag.MaticniBroj;
                Zaliha.KolicinaNaStanju = (int)numKolicina.Value;
                Zaliha.DatumPoslednjeIsporuke = dtpDatumIsporuke.Value;

                bool uspeh = DTOManager.sacuvajZalihu(Zaliha);

                if (uspeh)
                {
                    MessageBox.Show("Zaliha je uspešno sačuvana!");
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Greška prilikom čuvanja zalihe!");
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