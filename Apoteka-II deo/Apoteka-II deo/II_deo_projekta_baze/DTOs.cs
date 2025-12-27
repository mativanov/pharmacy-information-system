using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace II_deo_projekta_baze
{
    public class DTOs
    {
        #region Zaposleni
        public class ZaposleniBasic
        {
            public string MaticniBroj { get; set; }
            public string Ime { get; set; }
            public string Prezime { get; set; }
            public DateTime DatumRodjenja { get; set; }
            public string Telefon { get; set; }
            public string Adresa { get; set; }
            public DateTime DatumZaposlenja { get; set; }
            public string TipPosla { get; set; }
            public string Lozinka { get; set; }

            public ZaposleniBasic() { }

            public ZaposleniBasic(string maticni, string ime, string prezime, DateTime datumRodj, string telefon, string adresa, DateTime datumZap, string tipPosla)
            {
                this.MaticniBroj = maticni;
                this.Ime = ime;
                this.Prezime = prezime;
                this.DatumRodjenja = datumRodj;
                this.Telefon = telefon;
                this.Adresa = adresa;
                this.DatumZaposlenja = datumZap;
                this.TipPosla = tipPosla;
            }
        }

        public class ZaposleniPregled
        {
            public string MaticniBroj { get; set; }
            public string Ime { get; set; }
            public string Prezime { get; set; }
            public DateTime DatumRodjenja { get; set; }
            public string Telefon { get; set; }
            public string Adresa { get; set; }
            public DateTime DatumZaposlenja { get; set; }
            public string TipPosla { get; set; }
            public string ImeIPrezime => $"{Ime} {Prezime}";

            public ZaposleniPregled() { }

            public ZaposleniPregled(string maticni, string ime, string prezime, string tipPosla)
            {
                this.MaticniBroj = maticni;
                this.Ime = ime;
                this.Prezime = prezime;
                this.TipPosla = tipPosla;
            }
        }
        #endregion

        #region Farmaceut
        public class FarmaceutBasic
        {
            public string MaticniBroj { get; set; }
            public DateTime DatumDiplomiranja { get; set; }
            public string BrojLicence { get; set; }
            public DateTime DatumObnove { get; set; }
            public string Specijalnost { get; set; }

            public FarmaceutBasic() { }

            public FarmaceutBasic(string maticni, DateTime datumDipl, string brojLicence, DateTime datumObnove, string specijalnost)
            {
                this.MaticniBroj = maticni;
                this.DatumDiplomiranja = datumDipl;
                this.BrojLicence = brojLicence;
                this.DatumObnove = datumObnove;
                this.Specijalnost = specijalnost;
            }
        }

        public class FarmaceutPregled
        {
            public string MaticniBroj { get; set; }
            public string ImeIPrezime { get; set; }
            public string Ime { get; set; }
            public string Prezime { get; set; }
            public string BrojLicence { get; set; }
            public string Specijalnost { get; set; }

            public FarmaceutPregled() { }

            public FarmaceutPregled(string maticni, string ime, string prezime, string brojLicence, string specijalnost)
            {
                this.MaticniBroj = maticni;
                this.Ime = ime;
                this.Prezime = prezime;
                this.ImeIPrezime = $"{ime} {prezime}";
                this.BrojLicence = brojLicence;
                this.Specijalnost = specijalnost;
            }
        }
        #endregion

        #region Tehnicar
        public class TehnicarBasic
        {
            public string MaticniBroj { get; set; }

            public TehnicarBasic() { }

            public TehnicarBasic(string maticni)
            {
                this.MaticniBroj = maticni;
            }
        }

        public class TehnicarPregled
        {
            public string MaticniBroj { get; set; }
            public string ImeIPrezime { get; set; }

            public TehnicarPregled() { }

            public TehnicarPregled(string maticni, string ime, string prezime)
            {
                this.MaticniBroj = maticni;
                this.ImeIPrezime = $"{ime} {prezime}";
            }
        }
        #endregion

        #region Menadzer
        public class MenadzerBasic
        {
            public string MaticniBroj { get; set; }

            public MenadzerBasic() { }

            public MenadzerBasic(string maticni)
            {
                this.MaticniBroj = maticni;
            }
        }

        public class MenadzerPregled
        {
            public string MaticniBroj { get; set; }
            public string ImeIPrezime { get; set; }

            public MenadzerPregled() { }

            public MenadzerPregled(string maticni, string ime, string prezime)
            {
                this.MaticniBroj = maticni;
                this.ImeIPrezime = $"{ime} {prezime}";
            }
        }
        #endregion

        #region ProdajnaJedinica
        public class ProdajnaJedinicaBasic
        {
            public int Id { get; set; }
            public string Broj { get; set; }
            public string Ulica { get; set; }
            public string PostanskiBroj { get; set; }
            public string Naziv { get; set; }
            public string Tip { get; set; }
            public string Mesto { get; set; }
            public string RadnoVreme { get; set; }
            public string MaticniBrojFarmaceuta { get; set; }
            public string Adresa { get; set; }
            public string OdgovorniFarmaceut { get; set; }

            public ProdajnaJedinicaBasic() { }

            public ProdajnaJedinicaBasic(int id, string broj, string ulica, string postanskiBroj, string naziv, string tip, string mesto, string radnoVreme, string farmaceut)
            {
                this.Id = id;
                this.Broj = broj;
                this.Ulica = ulica;
                this.PostanskiBroj = postanskiBroj;
                this.Naziv = naziv;
                this.Tip = tip;
                this.Mesto = mesto;
                this.RadnoVreme = radnoVreme;
                this.MaticniBrojFarmaceuta = farmaceut;
            }
        }

        public class ProdajnaJedinicaPregled
        {
            public int Id { get; set; }
            public string Naziv { get; set; }
            public string Tip { get; set; }
            public string Adresa { get; set; }
            public string Mesto { get; set; }
            public string OdgovorniFarmaceut { get; set; }

            public ProdajnaJedinicaPregled() { }

            public ProdajnaJedinicaPregled(int id, string naziv, string tip, string ulica, string broj, string mesto, string farmaceut)
            {
                this.Id = id;
                this.Naziv = naziv;
                this.Tip = tip;
                this.Adresa = $"{ulica} {broj}";
                this.Mesto = mesto;
                this.OdgovorniFarmaceut = farmaceut;
            }
        }
        #endregion

        #region Lek
        public class LekBasic
        {
            public string KomercijaliNaziv { get; set; }
            public string HemijskiNaziv { get; set; }
            public string Dejstvo { get; set; }
            public string NezeljenjeEfekti { get; set; }
            public string Indikacije { get; set; }
            public string Kontraindikacije { get; set; }
            public int ProizvodjacId { get; set; }
            public string Proizvodjac { get; set; }

            public LekBasic() { }

            public LekBasic(string komercijalni, string hemijski, string dejstvo, string nuspojave, string indikacije, string kontraindikacije, int proizvodjac)
            {
                this.KomercijaliNaziv = komercijalni;
                this.HemijskiNaziv = hemijski;
                this.Dejstvo = dejstvo;
                this.NezeljenjeEfekti = nuspojave;
                this.Indikacije = indikacije;
                this.Kontraindikacije = kontraindikacije;
                this.ProizvodjacId = proizvodjac;
            }
        }

        public class LekPregled
        {
            public string KomercijaliNaziv { get; set; }
            public string HemijskiNaziv { get; set; }
            public string Dejstvo { get; set; }
            public string Proizvodjac { get; set; }

            public LekPregled() { }

            public LekPregled(string komercijalni, string hemijski, string dejstvo, string proizvodjac)
            {
                this.KomercijaliNaziv = komercijalni;
                this.HemijskiNaziv = hemijski;
                this.Dejstvo = dejstvo;
                this.Proizvodjac = proizvodjac;
            }
        }
        #endregion

        #region Recept
        public class ReceptBasic
        {
            public string Serijski_broj { get; set; }
            public string SifraLekara { get; set; }
            public DateTime Datum { get; set; }
            public string Status { get; set; }
            public string NazivUstanove { get; set; }
            public int ProdajnaJedinicaId { get; set; }

            public ReceptBasic() { }

            public ReceptBasic(string serijski, string sifraLekara, DateTime datum, string status, string nazivUstanove, int prodajnaJedinica)
            {
                this.Serijski_broj = serijski;
                this.SifraLekara = sifraLekara;
                this.Datum = datum;
                this.Status = status;
                this.NazivUstanove = nazivUstanove;
                this.ProdajnaJedinicaId = prodajnaJedinica;
            }
        }

        public class ReceptPregled
        {
            public int Id { get; set; }
            public string SerijskiBroj { get; set; }
            public DateTime DatumIzdavanja { get; set; }
            public string StatusRecepta { get; set; }
            public string SifraLekara { get; set; }
            public string NazivApoteke { get; set; }

            public ReceptPregled() { }

            public ReceptPregled(string serijski, DateTime datum, string status, string sifraLekara, string nazivApoteke)
            {
                this.SerijskiBroj = serijski;
                this.DatumIzdavanja = datum;
                this.StatusRecepta = status;
                this.SifraLekara = sifraLekara;
                this.NazivApoteke = nazivApoteke;
            }
        }
        #endregion

        #region Zaliha
        public class ZalihaBasic
        {
            public int Id { get; set; }
            public DateTime? DatumPoslednjeIsporuke { get; set; }
            public int KolicinaNaStanju { get; set; }
            public int ProdajnaJedinicaId { get; set; }
            public string KomercijalniNazivLeka { get; set; }
            public string MaticniBrojMagacionera { get; set; }

            public ZalihaBasic() { }

            public ZalihaBasic(int id, DateTime? datumIsporuke, int kolicina, int prodajnaJedinica, string lek, string magacioner)
            {
                this.Id = id;
                this.DatumPoslednjeIsporuke = datumIsporuke;
                this.KolicinaNaStanju = kolicina;
                this.ProdajnaJedinicaId = prodajnaJedinica;
                this.KomercijalniNazivLeka = lek;
                this.MaticniBrojMagacionera = magacioner;
            }
        }

        public class ZalihaPregled
        {
            public int Id { get; set; }
            public string LekNaziv { get; set; }
            public int Kolicina { get; set; }
            public string ProdajnaJedinicaNaziv { get; set; }
            public string OdgovornaOsoba { get; set; }
            public DateTime DatumIsporuke { get; set; }
            public DateTime DatumIsteka { get; set; }

            public ZalihaPregled() { }

            public ZalihaPregled(int id, string nazivLeka, int kolicina, string nazivApoteke, string odgovornaOsoba)
            {
                this.Id = id;
                this.LekNaziv = nazivLeka;
                this.Kolicina = kolicina;
                this.ProdajnaJedinicaNaziv = nazivApoteke;
                this.OdgovornaOsoba = odgovornaOsoba;
            }
        }
        #endregion

        #region OblikPakovanja
        public class OblikPakovanjaBasic
        {
            public int Id { get; set; }
            public DateTime RokTrajanja { get; set; }
            public string NacinCuvanja { get; set; }
            public string Ambalaza { get; set; }
            public string VelicinaPakovanja { get; set; }
            public decimal KolicinaAktivneSupstance { get; set; }
            public string JedinicaMere { get; set; }
            public string KomercijalniNazivLeka { get; set; }

            public OblikPakovanjaBasic() { }

            public OblikPakovanjaBasic(int id, DateTime rok, string nacin, string ambalaza, string velicina, decimal kolicina, string jedinica, string lek)
            {
                this.Id = id;
                this.RokTrajanja = rok;
                this.NacinCuvanja = nacin;
                this.Ambalaza = ambalaza;
                this.VelicinaPakovanja = velicina;
                this.KolicinaAktivneSupstance = kolicina;
                this.JedinicaMere = jedinica;
                this.KomercijalniNazivLeka = lek;
            }
        }

        public class OblikPakovanjaPregled
        {
            public int Id { get; set; }
            public string NazivLeka { get; set; }
            public string Ambalaza { get; set; }
            public string VelicinaPakovanja { get; set; }
            public decimal KolicinaAktivneSupstance { get; set; }

            public OblikPakovanjaPregled() { }

            public OblikPakovanjaPregled(int id, string nazivLeka, string ambalaza, string velicina, decimal kolicina)
            {
                this.Id = id;
                this.NazivLeka = nazivLeka;
                this.Ambalaza = ambalaza;
                this.VelicinaPakovanja = velicina;
                this.KolicinaAktivneSupstance = kolicina;
            }
        }
        #endregion

        #region Proizvodjac
        public class ProizvodjacBasic
        {
            public int Id { get; set; }
            public string Zemlja { get; set; }
            public string Sertifikati { get; set; }
            public string Kontakti { get; set; }

            public ProizvodjacBasic() { }

            public ProizvodjacBasic(int id, string zemlja, string sertifikati, string kontakti)
            {
                this.Id = id;
                this.Zemlja = zemlja;
                this.Sertifikati = sertifikati;
                this.Kontakti = kontakti;
            }
        }

        public class ProizvodjacPregled
        {
            public int Id { get; set; }
            public string Zemlja { get; set; }
            public string Kontakti { get; set; }

            public ProizvodjacPregled() { }

            public ProizvodjacPregled(int id, string zemlja, string kontakti)
            {
                this.Id = id;
                this.Zemlja = zemlja;
                this.Kontakti = kontakti;
            }
        }
        #endregion

        #region RasporedRada
        public class RasporedRadaBasic
        {
            public int Id { get; set; }
            public DateTime Datum { get; set; }
            public string Smena { get; set; }
            public string DanUNedelji { get; set; }
            public DateTime VremePocetka { get; set; }
            public DateTime VremeKraja { get; set; }
            public string MaticniBrojZaposlenog { get; set; }
            public int ProdajnaJedinicaId { get; set; }

            public RasporedRadaBasic() { }

            public RasporedRadaBasic(int id, DateTime datum, string smena, string dan, DateTime pocetak, DateTime kraj, string zaposleni, int prodajnaJedinica)
            {
                this.Id = id;
                this.Datum = datum;
                this.Smena = smena;
                this.DanUNedelji = dan;
                this.VremePocetka = pocetak;
                this.VremeKraja = kraj;
                this.MaticniBrojZaposlenog = zaposleni;
                this.ProdajnaJedinicaId = prodajnaJedinica;
            }
        }

        public class RasporedRadaPregled
        {
            public int Id { get; set; }
            public DateTime Datum { get; set; }
            public string NazivApoteke { get; set; }
            public string VremeRada { get; set; }
            public string Zaposleni { get; set; }

            public RasporedRadaPregled() { }

            public RasporedRadaPregled(int id, DateTime datum, DateTime vremePocetka, DateTime vremeKraja, string nazivApoteke, string zaposleni)
            {
                this.Id = id;
                this.Datum = datum;
                this.NazivApoteke = nazivApoteke;
                this.VremeRada = $"{vremePocetka:HH:mm} - {vremeKraja:HH:mm}";
                this.Zaposleni = zaposleni;
            }
        }
        #endregion

        #region Kontrola
        public class KontrolaBasic
        {
            public int Id { get; set; }
            public DateTime Datum { get; set; }
            public string Napomena { get; set; }
            public string MaticniBrojMenadzera { get; set; }
            public int ProdajnaJedinicaId { get; set; }

            public KontrolaBasic() { }

            public KontrolaBasic(int id, DateTime datum, string napomena, string menadzer, int prodajnaJedinica)
            {
                this.Id = id;
                this.Datum = datum;
                this.Napomena = napomena;
                this.MaticniBrojMenadzera = menadzer;
                this.ProdajnaJedinicaId = prodajnaJedinica;
            }
        }

        public class KontrolaPregled
        {
            public int Id { get; set; }
            public DateTime Datum { get; set; }
            public string NazivApoteke { get; set; }
            public string Menadzer { get; set; }

            public KontrolaPregled() { }

            public KontrolaPregled(int id, DateTime datum, string nazivApoteke, string menadzer)
            {
                this.Id = id;
                this.Datum = datum;
                this.NazivApoteke = nazivApoteke;
                this.Menadzer = menadzer;
            }
        }
        #endregion
    }
}

