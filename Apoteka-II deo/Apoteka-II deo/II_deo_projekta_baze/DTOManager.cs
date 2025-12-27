using II_deo_projekta_baze.Entiteti;
using NHibernate;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NHibernate.Linq;
using static II_deo_projekta_baze.DTOs;
using System.Windows.Forms;

namespace II_deo_projekta_baze
{
    public class DTOManager
    {

        private static readonly string[] DozvoljeniTipoviPosla = new[] { "Farmaceut", "Magacioner", "Menadzer", "Tehnicar" };
        private static readonly StringComparer TipPoslaComparer = StringComparer.OrdinalIgnoreCase;

        private static string PronadjiValidanTipPosla(string tipPosla)
        {
            if (string.IsNullOrWhiteSpace(tipPosla))
            {
                return null;
            }

            return DozvoljeniTipoviPosla.FirstOrDefault(t => TipPoslaComparer.Equals(t, tipPosla.Trim()));
        }

        #region Zaposleni
        public static List<ZaposleniPregled> vratiZaposlenePregled()
        {
            List<ZaposleniPregled> zaposleniInfo = new List<ZaposleniPregled>();
            try
            {
                using (ISession s = DataLayer.GetSession())
                {
                    using (ITransaction t = s.BeginTransaction())
                    {
                        IEnumerable<Zaposleni> zaposleni = from z in s.Query<Zaposleni>() select z;

                        foreach (Zaposleni z in zaposleni)
                        {
                            ZaposleniPregled zp = new ZaposleniPregled();
                            zp.MaticniBroj = z.MaticniBroj;
                            zp.Ime = z.Ime;
                            zp.Prezime = z.Prezime;
                            zp.DatumRodjenja = z.DatumRodjenja;
                            zp.Telefon = z.Telefon;
                            zp.Adresa = z.Adresa;
                            zp.DatumZaposlenja = z.DatumZaposlenja;
                            zp.TipPosla = z.TipPosla;
                            zaposleniInfo.Add(zp);
                        }
                        t.Commit();
                    }
                }
            }
            catch (Exception ex)
            {
                string errorMessage = "Greška pri učitavanju zaposlenih:\n\n" + ex.Message;
                Console.WriteLine(ex.Message);
            }
            return zaposleniInfo;
        }

        public static ZaposleniBasic vratiZaposlenog(string maticniBroj)
        {
            ZaposleniBasic zaposleniBasic = null;
            try
            {
                using (ISession s = DataLayer.GetSession())
                {
                    using (ITransaction t = s.BeginTransaction())
                    {
                        Zaposleni zaposleni = s.Get<Zaposleni>(maticniBroj);
                        if (zaposleni != null)
                        {
                            zaposleniBasic = new ZaposleniBasic(
                                zaposleni.MaticniBroj,
                                zaposleni.Ime,
                                zaposleni.Prezime,
                                zaposleni.DatumRodjenja,
                                zaposleni.Telefon,
                                zaposleni.Adresa,
                                zaposleni.DatumZaposlenja,
                                zaposleni.TipPosla
                            );
                        }
                        t.Commit();
                    }
                }
            }
            catch (Exception ex)
            {
                string errorMessage = "Greška pri učitavanju zaposlenog:\n\n" + ex.Message + "\n\nStack Trace:\n" + ex.StackTrace;
                Console.WriteLine(ex.Message);
            }
            return zaposleniBasic;
        }

        public static IEnumerable<string> VratiDozvoljeneTipovePosla()
        {
            return DozvoljeniTipoviPosla.ToArray();
        }

        public static bool PromeniTipPosla(string maticniBroj, string noviTip)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(maticniBroj))
                {
                    throw new ArgumentException("Maticni broj mora biti naveden.", nameof(maticniBroj));
                }

                string normalizovanTip = NormalizujTipPosla(noviTip);

                using (ISession s = DataLayer.GetSession())
                using (ITransaction t = s.BeginTransaction())
                {
                    Zaposleni zaposleni = s.Get<Zaposleni>(maticniBroj);
                    if (zaposleni == null)
                    {
                        return false;
                    }

                    PromeniTipPosla(s, zaposleni, normalizovanTip);
                    t.Commit();
                    return true;
                }
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine(ex);
                return false;
            }
            catch (Exception ex)
            {
                string errorMessage = "Greska prilikom promene tipa posla:\n\n" + ex.Message;
                if (ex.InnerException != null)
                {
                    errorMessage += "\n\nInner Exception:\n" + ex.InnerException.Message;
                }
                Console.WriteLine(ex);
                return false;
            }
        }

        private static string NormalizujTipPosla(string tipPosla)
        {
            if (string.IsNullOrWhiteSpace(tipPosla))
            {
                throw new ArgumentException("Tip posla mora biti izabran.", nameof(tipPosla));
            }

            string trimmed = tipPosla.Trim();

            string validanTip = PronadjiValidanTipPosla(trimmed);
            if (validanTip != null)
            {
                return validanTip;
            }

            string dozvoljeni = string.Join(", ", DozvoljeniTipoviPosla);
            throw new ArgumentException($"Tip posla \"{trimmed}\" nije podrzan. Dozvoljene vrednosti: {dozvoljeni}.");
        }

        private static void PromeniTipPosla(ISession session, Zaposleni zaposleni, string noviTip)
        {
            if (session == null)
                throw new ArgumentNullException(nameof(session));
            if (zaposleni == null)
                throw new ArgumentNullException(nameof(zaposleni));

            string trenutniTip = zaposleni.TipPosla;

            if (TipPoslaComparer.Equals(trenutniTip, noviTip))
            {
                zaposleni.TipPosla = noviTip;
                session.SaveOrUpdate(zaposleni);
                return;
            }

            if (!string.IsNullOrWhiteSpace(trenutniTip))
            {
                ObrisiIzPodtabele(session, zaposleni.MaticniBroj, trenutniTip);
            }

            zaposleni.TipPosla = noviTip;
            session.SaveOrUpdate(zaposleni);
            DodajUPodtabelu(session, zaposleni.MaticniBroj, noviTip);
        }

        private static void ObrisiIzPodtabele(ISession session, string maticniBroj, string tipPosla)
        {
            var validanTip = PronadjiValidanTipPosla(tipPosla);
            if (validanTip == null)
            {
                return;
            }

            switch (validanTip)
            {
                case "Farmaceut":
                {
                    var farmaceut = session.Get<Farmaceut>(maticniBroj);
                    if (farmaceut != null)
                    {
                        session.Delete(farmaceut);
                    }
                    break;
                }
                case "Magacioner":
                {
                    var magacioner = session.Get<Magacioner>(maticniBroj);
                    if (magacioner != null)
                    {
                        session.Delete(magacioner);
                    }
                    break;
                }
                case "Menadzer":
                {
                    var menadzer = session.Get<Menadzer>(maticniBroj);
                    if (menadzer != null)
                    {
                        session.Delete(menadzer);
                    }
                    break;
                }
                case "Tehnicar":
                {
                    var tehnicar = session.Get<Tehnicar>(maticniBroj);
                    if (tehnicar != null)
                    {
                        session.Delete(tehnicar);
                    }
                    break;
                }
            }
        }

        private static void DodajUPodtabelu(ISession session, string maticniBroj, string tipPosla)
        {
            var validanTip = PronadjiValidanTipPosla(tipPosla);
            if (validanTip == null)
            {
                return;
            }

            switch (validanTip)
            {
                case "Farmaceut":
                {
                    if (session.Get<Farmaceut>(maticniBroj) == null)
                    {
                        var farmaceut = new Farmaceut
                        {
                            MaticniBroj = maticniBroj,
                            DatumDiplomiranja = DateTime.Today,
                            DatumObnove = DateTime.Today,
                            BrojLicence = "NEPOZNATO",
                            Specijalnost = null,
                            Zaposleni = session.Load<Zaposleni>(maticniBroj)
                        };
                        session.Save(farmaceut);
                    }
                    break;
                }
                case "Magacioner":
                {
                    if (session.Get<Magacioner>(maticniBroj) == null)
                    {
                        var magacioner = new Magacioner
                        {
                            MaticniBroj = maticniBroj,
                            Zaposleni = session.Load<Zaposleni>(maticniBroj)
                        };
                        session.Save(magacioner);
                    }
                    break;
                }
                case "Menadzer":
                {
                    if (session.Get<Menadzer>(maticniBroj) == null)
                    {
                        var menadzer = new Menadzer
                        {
                            MaticniBroj = maticniBroj,
                            Zaposleni = session.Load<Zaposleni>(maticniBroj)
                        };
                        session.Save(menadzer);
                    }
                    break;
                }
                case "Tehnicar":
                {
                    if (session.Get<Tehnicar>(maticniBroj) == null)
                    {
                        var tehnicar = new Tehnicar
                        {
                            MaticniBroj = maticniBroj,
                            Zaposleni = session.Load<Zaposleni>(maticniBroj)
                        };
                        session.Save(tehnicar);
                    }
                    break;
                }
            }
        }

        public static bool sacuvajZaposlenog(ZaposleniBasic zaposleniBasic)
        {
            try
            {
                if (zaposleniBasic == null)
                {
                    throw new ArgumentNullException(nameof(zaposleniBasic));
                }

                string maticniBroj = zaposleniBasic.MaticniBroj?.Trim();
                if (string.IsNullOrEmpty(maticniBroj))
                {
                    throw new ArgumentException("Maticni broj je obavezan.", nameof(DTOs.ZaposleniBasic.MaticniBroj));
                }

                string normalizovanTip = NormalizujTipPosla(zaposleniBasic.TipPosla);

                using (ISession s = DataLayer.GetSession())
                using (ITransaction t = s.BeginTransaction())
                {
                    Zaposleni zaposleni = s.Get<Zaposleni>(maticniBroj);
                    bool jeNovi = zaposleni == null;

                    if (jeNovi)
                    {
                        zaposleni = new Zaposleni
                        {
                            MaticniBroj = maticniBroj
                        };
                    }

                    zaposleni.Ime = zaposleniBasic.Ime?.Trim();
                    zaposleni.Prezime = zaposleniBasic.Prezime?.Trim();
                    zaposleni.DatumRodjenja = zaposleniBasic.DatumRodjenja;
                    zaposleni.Telefon = string.IsNullOrWhiteSpace(zaposleniBasic.Telefon) ? null : zaposleniBasic.Telefon.Trim();
                    zaposleni.Adresa = string.IsNullOrWhiteSpace(zaposleniBasic.Adresa) ? null : zaposleniBasic.Adresa.Trim();
                    zaposleni.DatumZaposlenja = zaposleniBasic.DatumZaposlenja;

                    if (jeNovi)
                    {
                        zaposleni.TipPosla = normalizovanTip;
                        s.Save(zaposleni);
                        DodajUPodtabelu(s, zaposleni.MaticniBroj, normalizovanTip);
                    }
                    else
                    {
                        PromeniTipPosla(s, zaposleni, normalizovanTip);
                    }

                    t.Commit();
                    return true;
                }
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine(ex);
                return false;
            }
            catch (Exception ex)
            {
                string errorMessage = "Greska prilikom cuvanja zaposlenog:\n\n" + ex.Message;
                if (ex.InnerException != null)
                {
                    errorMessage += "\n\nInner Exception:\n" + ex.InnerException.Message;
                }
                Console.WriteLine(ex);
                return false;
            }
        }

        public static bool obrisiZaposlenog(string maticniBroj)
        {
            try
            {
                using (ISession s = DataLayer.GetSession())
                {
                    using (ITransaction t = s.BeginTransaction())
                    {
                        var proveraQuery = s.CreateSQLQuery("SELECT COUNT(*) FROM Zaposleni WHERE Maticni_broj = :maticniBroj")
                            .SetParameter("maticniBroj", maticniBroj);
                        int count = Convert.ToInt32(proveraQuery.UniqueResult());

                        if (count == 0)
                        {
                            MessageBox.Show($"Zaposleni sa matičnim brojem {maticniBroj} nije pronađen.");
                            return false;
                        }


                        string[] sqlDeleteStatements = new[]
                        {
                            "DELETE FROM Sertifikati WHERE Maticni_broj_Zaposleni = :maticniBroj",
                            "DELETE FROM Kontrola WHERE Maticni_broj = :maticniBroj",
                            "DELETE FROM Radi WHERE Maticni_broj_Zaposleni = :maticniBroj",
                            "DELETE FROM Zaliha WHERE Maticni_broj_Magacioner = :maticniBroj",
                            "DELETE FROM Farmaceut WHERE Maticni_broj = :maticniBroj",
                            "DELETE FROM Magacioner WHERE Maticni_broj = :maticniBroj",
                            "DELETE FROM Menadzer WHERE Maticni_broj = :maticniBroj",
                            "DELETE FROM Tehnicar WHERE Maticni_broj = :maticniBroj",
                            "DELETE FROM Zaposleni WHERE Maticni_broj = :maticniBroj"
                        };

                        foreach (var sql in sqlDeleteStatements)
                        {
                            s.CreateSQLQuery(sql)
                                .SetParameter("maticniBroj", maticniBroj)
                                .ExecuteUpdate();
                        }

                        t.Commit();
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                string errorMessage = "Greška prilikom brisanja zaposlenog:\n\n" + ex.Message;
                if (ex.InnerException != null)
                {
                    errorMessage += "\n\nInner Exception:\n" + ex.InnerException.Message;
                }
                Console.WriteLine(ex.Message);
                return false;
            }
        }
        #endregion

        #region ProdajnaJedinica
        public static List<ProdajnaJedinicaPregled> vratiProdajneJedinicePregled()
        {
            List<ProdajnaJedinicaPregled> prodajneJediniceInfo = new List<ProdajnaJedinicaPregled>();
            try
            {
                using (ISession s = DataLayer.GetSession())
                {
                    using (ITransaction t = s.BeginTransaction())
                    {
                        IEnumerable<ProdajnaJedinica> prodajneJedinice = from pj in s.Query<ProdajnaJedinica>() select pj;

                        foreach (ProdajnaJedinica pj in prodajneJedinice)
                        {
                            string farmaceut = pj.OdgovorniFarmaceut != null && pj.OdgovorniFarmaceut.Zaposleni != null
                                ? $"{pj.OdgovorniFarmaceut.Zaposleni.Ime} {pj.OdgovorniFarmaceut.Zaposleni.Prezime}"
                                : "Nema odgovornog farmaceuta";

                            prodajneJediniceInfo.Add(new ProdajnaJedinicaPregled(
                                pj.Id, pj.Naziv, pj.Tip, pj.Ulica, pj.Broj, pj.Mesto, farmaceut));
                        }
                        t.Commit();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Greška pri učitavanju prodajnih jedinica: " + ex.Message);
                Console.WriteLine(ex.Message);
            }
            return prodajneJediniceInfo;
        }

        public static ProdajnaJedinicaBasic vratiProdajnuJedinicu(int id)
        {
            ProdajnaJedinicaBasic prodajnaJedinicaBasic = null;
            try
            {
                ISession s = DataLayer.GetSession();
                ProdajnaJedinica prodajnaJedinica = s.Get<ProdajnaJedinica>(id);
                if (prodajnaJedinica != null)
                {
                    prodajnaJedinicaBasic = new ProdajnaJedinicaBasic();
                    prodajnaJedinicaBasic.Id = prodajnaJedinica.Id;
                    prodajnaJedinicaBasic.Broj = prodajnaJedinica.Broj;
                    prodajnaJedinicaBasic.Ulica = prodajnaJedinica.Ulica;
                    prodajnaJedinicaBasic.PostanskiBroj = prodajnaJedinica.PostanskiBroj;
                    prodajnaJedinicaBasic.Naziv = prodajnaJedinica.Naziv;
                    prodajnaJedinicaBasic.Tip = prodajnaJedinica.Tip;
                    prodajnaJedinicaBasic.Mesto = prodajnaJedinica.Mesto;
                    prodajnaJedinicaBasic.RadnoVreme = "N/A";
                    prodajnaJedinicaBasic.MaticniBrojFarmaceuta = prodajnaJedinica.OdgovorniFarmaceut?.MaticniBroj;
                    prodajnaJedinicaBasic.Adresa = $"{prodajnaJedinica.Ulica} {prodajnaJedinica.Broj}".Trim();
                    prodajnaJedinicaBasic.OdgovorniFarmaceut = $"{prodajnaJedinica.OdgovorniFarmaceut?.Zaposleni?.Ime} {prodajnaJedinica.OdgovorniFarmaceut?.Zaposleni?.Prezime}".Trim();
                }
                s.Close();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                throw;
            }
            return prodajnaJedinicaBasic;
        }
        #endregion

        #region Lek
        public static List<LekPregled> vratiLekovePregled()
        {
            List<LekPregled> lekoviInfo = new List<LekPregled>();
            try
            {
                using (ISession s = DataLayer.GetSession())
                {
                    using (ITransaction t = s.BeginTransaction())
                    {
                        IEnumerable<Lek> lekovi = from l in s.Query<Lek>() select l;

                        foreach (Lek l in lekovi)
                        {
                            string proizvodjac = l.Proizvodjac != null ? l.Proizvodjac.Zemlja : "Nepoznat proizvodjač";

                            lekoviInfo.Add(new LekPregled(
                                l.KomercijaliNaziv, l.HemijskiNaziv, l.Dejstvo, proizvodjac));
                        }
                        t.Commit();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                throw;
            }
            return lekoviInfo;
        }

        public static LekBasic vratiLek(string komercijaliNaziv)
        {
            LekBasic lekBasic = null;
            try
            {
                using (ISession s = DataLayer.GetSession())
                {
                    using (ITransaction t = s.BeginTransaction())
                    {
                        Lek lek = s.Get<Lek>(komercijaliNaziv);
                        if (lek != null)
                        {
                            lekBasic = new LekBasic();
                            lekBasic.KomercijaliNaziv = lek.KomercijaliNaziv;
                            lekBasic.HemijskiNaziv = lek.HemijskiNaziv;
                            lekBasic.Dejstvo = lek.Dejstvo;
                            lekBasic.NezeljenjeEfekti = "N/A"; 
                            lekBasic.Indikacije = "N/A"; 
                            lekBasic.Kontraindikacije = "N/A"; 
                            lekBasic.ProizvodjacId = lek.Proizvodjac?.Id ?? 0;
                            lekBasic.Proizvodjac = lek.Proizvodjac?.Zemlja ?? "N/A";
                        }
                        t.Commit();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                throw;
            }
            return lekBasic;
        }
        #endregion

        #region Zaliha
        public static List<ZalihaPregled> vratiZalihePregled()
        {
            List<ZalihaPregled> zaliheInfo = new List<ZalihaPregled>();
            try
            {
                using (ISession s = DataLayer.GetSession())
                {
                    using (ITransaction t = s.BeginTransaction())
                    {
                        IEnumerable<Zaliha> zalihe = from z in s.Query<Zaliha>() select z;

                        foreach (Zaliha z in zalihe)
                        {
                            string nazivApoteke = z.ProdajnaJedinica?.Naziv ?? "Nepoznata apoteka";
                            string odgovornaOsoba = z.OdgovornaOsoba?.Zaposleni != null
                                ? $"{z.OdgovornaOsoba.Zaposleni.Ime} {z.OdgovornaOsoba.Zaposleni.Prezime}"
                                : "Nepoznata osoba";

                            ZalihaPregled zp = new ZalihaPregled();
                            zp.Id = z.Id;
                            zp.LekNaziv = z.Lek?.KomercijaliNaziv ?? "Nepoznat lek";
                            zp.Kolicina = z.KolicinaNaStanju;
                            zp.ProdajnaJedinicaNaziv = nazivApoteke;
                            zp.OdgovornaOsoba = odgovornaOsoba;
                            zp.DatumIsporuke = z.DatumPoslednjeIsporuke;
                            zp.DatumIsteka = DateTime.Now.AddYears(1); 
                            zaliheInfo.Add(zp);
                        }
                        t.Commit();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                throw;
            }
            return zaliheInfo;
        }

        public static ZalihaBasic vratiZalihu(int id)
        {
            ZalihaBasic zalihaBasic = null;
            try
            {
                using (ISession s = DataLayer.GetSession())
                {
                    using (ITransaction t = s.BeginTransaction())
                    {
                        Zaliha zaliha = s.Get<Zaliha>(id);
                        if (zaliha != null)
                        {
                            zalihaBasic = new ZalihaBasic();
                            zalihaBasic.Id = zaliha.Id;
                            zalihaBasic.KomercijalniNazivLeka = zaliha.Lek?.KomercijaliNaziv;
                            zalihaBasic.ProdajnaJedinicaId = zaliha.ProdajnaJedinica?.Id ?? 0;
                            zalihaBasic.MaticniBrojMagacionera = zaliha.OdgovornaOsoba?.MaticniBroj;
                            zalihaBasic.KolicinaNaStanju = zaliha.KolicinaNaStanju;
                            zalihaBasic.DatumPoslednjeIsporuke = zaliha.DatumPoslednjeIsporuke;
                        }
                        t.Commit();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Greka pri ušitavanju zalihe: " + ex.Message);
                Console.WriteLine(ex.Message);
            }
            return zalihaBasic;
        }

        public static bool sacuvajZalihu(ZalihaBasic zalihaBasic)
        {
            try
            {
                using (ISession s = DataLayer.GetSession())
                {
                    using (ITransaction t = s.BeginTransaction())
                    {
                        if (zalihaBasic.Id != 0)
                        {
                            string sqlUpdate = @"UPDATE Zaliha
                                SET Kolicina_Na_Stanju = :kolicina,
                                    Datum_Poslednje_Isporuke = :datum,
                                    Komercijalni_naziv_Lek = :lek,
                                    ID_Prodajna_jedinica = :prodajnaJedinica,
                                    Maticni_broj_Magacioner = :magacioner
                                WHERE ID = :id";

                            s.CreateSQLQuery(sqlUpdate)
                                .SetParameter("kolicina", zalihaBasic.KolicinaNaStanju)
                                .SetParameter("datum", zalihaBasic.DatumPoslednjeIsporuke)
                                .SetParameter("lek", zalihaBasic.KomercijalniNazivLeka)
                                .SetParameter("prodajnaJedinica", zalihaBasic.ProdajnaJedinicaId)
                                .SetParameter("magacioner", zalihaBasic.MaticniBrojMagacionera)
                                .SetParameter("id", zalihaBasic.Id)
                                .ExecuteUpdate();
                        }
                        else
                        {
                            string sqlInsert = @"INSERT INTO Zaliha
                                (Kolicina_Na_Stanju, Datum_Poslednje_Isporuke, Komercijalni_naziv_Lek, ID_Prodajna_jedinica, Maticni_broj_Magacioner)
                                VALUES
                                (:kolicina, :datum, :lek, :prodajnaJedinica, :magacioner)";

                            s.CreateSQLQuery(sqlInsert)
                                .SetParameter("kolicina", zalihaBasic.KolicinaNaStanju)
                                .SetParameter("datum", zalihaBasic.DatumPoslednjeIsporuke)
                                .SetParameter("lek", zalihaBasic.KomercijalniNazivLeka)
                                .SetParameter("prodajnaJedinica", zalihaBasic.ProdajnaJedinicaId)
                                .SetParameter("magacioner", zalihaBasic.MaticniBrojMagacionera)
                                .ExecuteUpdate();
                        }

                        t.Commit();
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                string errorMessage = "Greška prilikom čuvanja zalihe:\n\n" + ex.Message;
                if (ex.InnerException != null)
                {
                    errorMessage += "\n\nInner Exception:\n" + ex.InnerException.Message;
                }
                Console.WriteLine(ex.Message);
                return false;
            }
        }

        public static bool obrisiZalihu(int id)
        {
            try
            {
                using (ISession s = DataLayer.GetSession())
                {
                    using (ITransaction t = s.BeginTransaction())
                    {
                        var proveraQuery = s.CreateSQLQuery("SELECT COUNT(*) FROM Zaliha WHERE ID = :id")
                            .SetParameter("id", id);
                        int count = Convert.ToInt32(proveraQuery.UniqueResult());

                        if (count == 0)
                        {
                            MessageBox.Show($"Zaliha sa ID {id} nije pronađena.");
                            return false;
                        }

                        string sqlZaliha = "DELETE FROM Zaliha WHERE ID = :id";
                        s.CreateSQLQuery(sqlZaliha)
                            .SetParameter("id", id)
                            .ExecuteUpdate();

                        t.Commit();
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                string errorMessage = "Greška prilikom brisanja zalihe:\n\n" + ex.Message;
                if (ex.InnerException != null)
                {
                    errorMessage += "\n\nInner Exception:\n" + ex.InnerException.Message;
                }
                Console.WriteLine(ex.Message);
                return false;
            }
        }

        public static List<ZaposleniPregled> vratiMagacionerePregled()
        {
            List<ZaposleniPregled> magacioneriInfo = new List<ZaposleniPregled>();
            try
            {
                using (ISession s = DataLayer.GetSession())
                {
                    using (ITransaction t = s.BeginTransaction())
                    {
                        var magacioneri = s.Query<Magacioner>().ToList();

                        foreach (Magacioner magacioner in magacioneri)
                        {
                            var zaposleni = magacioner.Zaposleni;
                            if (zaposleni == null)
                            {
                                continue;
                            }

                            ZaposleniPregled zp = new ZaposleniPregled
                            {
                                MaticniBroj = zaposleni.MaticniBroj,
                                Ime = zaposleni.Ime,
                                Prezime = zaposleni.Prezime,
                                DatumRodjenja = zaposleni.DatumRodjenja,
                                Telefon = zaposleni.Telefon,
                                Adresa = zaposleni.Adresa,
                                DatumZaposlenja = zaposleni.DatumZaposlenja,
                                TipPosla = string.IsNullOrWhiteSpace(zaposleni.TipPosla) ? "Magacioner" : zaposleni.TipPosla
                            };

                            magacioneriInfo.Add(zp);
                        }
                        t.Commit();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Greska pri ucitavanju magacionera: " + ex.Message);
                Console.WriteLine(ex.Message);
            }
            return magacioneriInfo;
        }
        #endregion

        #region Recept
        public static List<ReceptPregled> vratiReceptePregled()
        {
            List<ReceptPregled> receptiInfo = new List<ReceptPregled>();
            int idCounter = 1;
            try
            {
                using (ISession s = DataLayer.GetSession())
                {
                    using (ITransaction t = s.BeginTransaction())
                    {
                        IEnumerable<Recept> recepti = from r in s.Query<Recept>() select r;

                        foreach (Recept r in recepti)
                        {
                            string nazivApoteke = r.ProdajnaJedinica?.Naziv ?? "Nepoznata apoteka";

                            ReceptPregled rp = new ReceptPregled();
                            rp.Id = idCounter++; 
                            rp.SerijskiBroj = r.Serijski_broj;
                            rp.DatumIzdavanja = r.Datum;
                            rp.StatusRecepta = r.Status;
                            rp.SifraLekara = r.SifraLekara ?? "";
                            rp.NazivApoteke = nazivApoteke;
                            receptiInfo.Add(rp);
                        }
                        t.Commit();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Greška pri ušitavanju recepata: " + ex.Message);
                Console.WriteLine(ex.Message);
            }
            return receptiInfo;
        }
        #endregion

        #region Farmaceut
        public static List<FarmaceutPregled> vratiFarmaceutePregled()
        {
            List<FarmaceutPregled> farmaceutiInfo = new List<FarmaceutPregled>();
            try
            {
                using (ISession s = DataLayer.GetSession())
                {
                    using (ITransaction t = s.BeginTransaction())
                    {
                        IEnumerable<Farmaceut> farmaceuti = from f in s.Query<Farmaceut>() select f;

                        foreach (Farmaceut f in farmaceuti)
                        {
                            string ime = f.Zaposleni?.Ime ?? "Nepoznato";
                            string prezime = f.Zaposleni?.Prezime ?? "ime";

                            farmaceutiInfo.Add(new FarmaceutPregled(
                                f.MaticniBroj, ime, prezime, f.BrojLicence, f.Specijalnost));
                        }
                        t.Commit();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                throw;
            }
            return farmaceutiInfo;
        }

        public static FarmaceutBasic vratiFarmaceuta(string maticniBroj)
        {
            FarmaceutBasic farmaceutBasic = null;
            try
            {
                ISession s = DataLayer.GetSession();
                Farmaceut farmaceut = s.Get<Farmaceut>(maticniBroj);
                if (farmaceut != null)
                {
                    farmaceutBasic = new FarmaceutBasic(
                        farmaceut.MaticniBroj,
                        farmaceut.DatumDiplomiranja,
                        farmaceut.BrojLicence,
                        farmaceut.DatumObnove,
                        farmaceut.Specijalnost
                    );
                }
                s.Close();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                throw;
            }
            return farmaceutBasic;
        }

        public static List<FarmaceutBasic> vratiSveFarmaceute()
        {
            List<FarmaceutBasic> farmaceuti = new List<FarmaceutBasic>();
            try
            {
                using (ISession s = DataLayer.GetSession())
                {
                    var sviFarmaceuti = s.Query<Farmaceut>().ToList();

                    foreach (var farmaceut in sviFarmaceuti)
                    {
                        farmaceuti.Add(new FarmaceutBasic(
                            farmaceut.MaticniBroj,
                            farmaceut.DatumDiplomiranja,
                            farmaceut.BrojLicence,
                            farmaceut.DatumObnove,
                            farmaceut.Specijalnost
                        )
                         );
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                throw;
            }

            return farmaceuti;
        }


        public static bool sacuvajFarmaceuta(FarmaceutBasic farmaceutBasic)
        {
            try
            {
                using (ISession s = DataLayer.GetSession())
                {
                    using (ITransaction t = s.BeginTransaction())
                    {
                        Farmaceut farmaceut = s.Get<Farmaceut>(farmaceutBasic.MaticniBroj);
                        if (farmaceut == null)
                        {
                            farmaceut = new Farmaceut();
                            farmaceut.MaticniBroj = farmaceutBasic.MaticniBroj;
                        }
                        farmaceut.BrojLicence = farmaceutBasic.BrojLicence;
                        farmaceut.Specijalnost = farmaceutBasic.Specijalnost;

                        s.SaveOrUpdate(farmaceut);
                        t.Commit();
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return false;
            }
        }

        public static bool obrisiFarmaceuta(string maticniBroj)
        {
            try
            {
                using (ISession s = DataLayer.GetSession())
                {
                    using (ITransaction t = s.BeginTransaction())
                    {
                        Farmaceut farmaceut = s.Get<Farmaceut>(maticniBroj);
                        if (farmaceut != null)
                        {
                            s.Delete(farmaceut);
                            t.Commit();
                            return true;
                        }
                        t.Rollback();
                        return false;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return false;
            }
        }



        public static bool sacuvajLek(LekBasic lekBasic)
        {
            try
            {
                using (ISession s = DataLayer.GetSession())
                {
                    using (ITransaction t = s.BeginTransaction())
                    {
                        var proveraQuery = s.CreateSQLQuery("SELECT COUNT(*) FROM Lek WHERE Komercijalni_naziv = :naziv")
                            .SetParameter("naziv", lekBasic.KomercijaliNaziv);
                        int count = Convert.ToInt32(proveraQuery.UniqueResult());

                        if (count > 0)
                        {
                            string sqlUpdate = @"UPDATE Lek
                                SET Hemijski_naziv = :hemijskiNaziv,
                                    Dejstvo = :dejstvo,
                                    Firma_id = :firmaId
                                WHERE Komercijalni_naziv = :komercijaliNaziv";

                            s.CreateSQLQuery(sqlUpdate)
                                .SetParameter("hemijskiNaziv", lekBasic.HemijskiNaziv)
                                .SetParameter("dejstvo", lekBasic.Dejstvo)
                                .SetParameter("firmaId", lekBasic.ProizvodjacId)
                                .SetParameter("komercijaliNaziv", lekBasic.KomercijaliNaziv)
                                .ExecuteUpdate();
                        }
                        else
                        {
                            string sqlInsert = @"INSERT INTO Lek
                                (Komercijalni_naziv, Hemijski_naziv, Dejstvo, Firma_id)
                                VALUES
                                (:komercijaliNaziv, :hemijskiNaziv, :dejstvo, :firmaId)";

                            s.CreateSQLQuery(sqlInsert)
                                .SetParameter("komercijaliNaziv", lekBasic.KomercijaliNaziv)
                                .SetParameter("hemijskiNaziv", lekBasic.HemijskiNaziv)
                                .SetParameter("dejstvo", lekBasic.Dejstvo)
                                .SetParameter("firmaId", lekBasic.ProizvodjacId)
                                .ExecuteUpdate();
                        }

                        t.Commit();
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                string errorMessage = "Greška prilikom čuvanja leka:\n\n" + ex.Message;
                if (ex.InnerException != null)
                {
                    errorMessage += "\n\nInner Exception:\n" + ex.InnerException.Message;
                }
                Console.WriteLine(ex.Message);
                return false;
            }
        }

        public static bool obrisiLek(string komercijaliNaziv)
        {
            try
            {
                using (ISession s = DataLayer.GetSession())
                {
                    using (ITransaction t = s.BeginTransaction())
                    {
                        var proveraQuery = s.CreateSQLQuery("SELECT COUNT(*) FROM Lek WHERE Komercijalni_naziv = :naziv")
                            .SetParameter("naziv", komercijaliNaziv);
                        int count = Convert.ToInt32(proveraQuery.UniqueResult());

                        if (count == 0)
                        {
                            MessageBox.Show($"Lek sa nazivom {komercijaliNaziv} nije pronađen.");
                            return false;
                        }

                        string sqlStavkeRecepta = "DELETE FROM Stavke_Recepta WHERE Komercijalni_naziv_Lek = :naziv";
                        s.CreateSQLQuery(sqlStavkeRecepta)
                            .SetParameter("naziv", komercijaliNaziv)
                            .ExecuteUpdate();

                        string sqlProdajaRecept = "DELETE FROM Prodaja_Recept WHERE Komercijalni_naziv_Lek = :naziv";
                        s.CreateSQLQuery(sqlProdajaRecept)
                            .SetParameter("naziv", komercijaliNaziv)
                            .ExecuteUpdate();

                        string sqlDolaze = "DELETE FROM Dolaze WHERE Komercijalni_naziv_Lek = :naziv";
                        s.CreateSQLQuery(sqlDolaze)
                            .SetParameter("naziv", komercijaliNaziv)
                            .ExecuteUpdate();

                        string sqlPripadaKategoriji = "DELETE FROM Pripada_Kategoriji WHERE Komercijalni_naziv_Lek = :naziv";
                        s.CreateSQLQuery(sqlPripadaKategoriji)
                            .SetParameter("naziv", komercijaliNaziv)
                            .ExecuteUpdate();

                        string sqlIndikacije = "DELETE FROM Indikacije WHERE Komercijalni_naziv_Lek = :naziv";
                        s.CreateSQLQuery(sqlIndikacije)
                            .SetParameter("naziv", komercijaliNaziv)
                            .ExecuteUpdate();

                        string sqlKontraindikacije = "DELETE FROM Kontraindikacije WHERE Komercijalni_naziv_Lek = :naziv";
                        s.CreateSQLQuery(sqlKontraindikacije)
                            .SetParameter("naziv", komercijaliNaziv)
                            .ExecuteUpdate();

                        string sqlNezeljenEfekti = "DELETE FROM Nezeljeni_Efekti WHERE Komercijalni_naziv_Lek = :naziv";
                        s.CreateSQLQuery(sqlNezeljenEfekti)
                            .SetParameter("naziv", komercijaliNaziv)
                            .ExecuteUpdate();

                        string sqlPrimarnaGrupa = "DELETE FROM Primarna_Grupa WHERE Komercijalni_naziv_Lek = :naziv";
                        s.CreateSQLQuery(sqlPrimarnaGrupa)
                            .SetParameter("naziv", komercijaliNaziv)
                            .ExecuteUpdate();

                        string sqlOblikPakovanja = "DELETE FROM Oblik_Pakovanja WHERE Komercijalni_naziv_Lek = :naziv";
                        s.CreateSQLQuery(sqlOblikPakovanja)
                            .SetParameter("naziv", komercijaliNaziv)
                            .ExecuteUpdate();

                        string sqlZalihe = "DELETE FROM Zaliha WHERE Komercijalni_naziv_Lek = :naziv";
                        s.CreateSQLQuery(sqlZalihe)
                            .SetParameter("naziv", komercijaliNaziv)
                            .ExecuteUpdate();

                        string sqlLek = "DELETE FROM Lek WHERE Komercijalni_naziv = :naziv";
                        s.CreateSQLQuery(sqlLek)
                            .SetParameter("naziv", komercijaliNaziv)
                            .ExecuteUpdate();

                        t.Commit();
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                string errorMessage = "Greška prilikom brisanja leka:\n\n" + ex.Message;
                if (ex.InnerException != null)
                {
                    errorMessage += "\n\nInner Exception:\n" + ex.InnerException.Message;
                }
                Console.WriteLine(ex.Message);
                return false;
            }
        }

        #region Proizvodjac
        public static List<ProizvodjacPregled> vratiProizvodjacePregled()
        {
            List<ProizvodjacPregled> proizvodjaciInfo = new List<ProizvodjacPregled>();
            try
            {
                using (ISession s = DataLayer.GetSession())
                {
                    using (ITransaction t = s.BeginTransaction())
                    {
                        IEnumerable<Proizvodjac> proizvodjaci = from p in s.Query<Proizvodjac>() select p;

                        foreach (Proizvodjac p in proizvodjaci)
                        {
                            ProizvodjacPregled pp = new ProizvodjacPregled();
                            pp.Id = p.Id;
                            pp.Zemlja = p.Zemlja ?? "Nepoznata zemlja";
                            pp.Kontakti = "N/A"; 
                            proizvodjaciInfo.Add(pp);
                        }
                        t.Commit();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Greška pri ušitavanju proizvođaša: " + ex.Message);
                Console.WriteLine(ex.Message);
            }
            return proizvodjaciInfo;
        }
        #endregion

        public static bool sacuvajProdajnuJedinicu(ProdajnaJedinicaBasic pjBasic)
        {
            try
            {
                pjBasic.Broj = pjBasic.Broj?.Trim();
                pjBasic.Ulica = pjBasic.Ulica?.Trim();

                if (string.IsNullOrWhiteSpace(pjBasic.Broj))
                {
                    return false;
                }

                if (string.IsNullOrWhiteSpace(pjBasic.Ulica))
                {
                    return false;
                }

                using (ISession s = DataLayer.GetSession())
                {
                    using (ITransaction t = s.BeginTransaction())
                    {
                        if (pjBasic.Id != 0)
                        {
                            string sqlUpdate = @"UPDATE Prodajna_jedinica
                                SET Broj = :broj,
                                    Ulica = :ulica,
                                    Postanski_broj = :postanskiBroj,
                                    Naziv = :naziv,
                                    Tip = :tip,
                                    Mesto = :mesto,
                                    Maticni_broj_Farmaceut = :farmaceut
                                WHERE ID = :id";

                            s.CreateSQLQuery(sqlUpdate)
                                .SetParameter("broj", pjBasic.Broj)
                                .SetParameter("ulica", pjBasic.Ulica)
                                .SetParameter("postanskiBroj", pjBasic.PostanskiBroj)
                                .SetParameter("naziv", pjBasic.Naziv)
                                .SetParameter("tip", pjBasic.Tip)
                                .SetParameter("mesto", pjBasic.Mesto)
                                .SetParameter("farmaceut", pjBasic.MaticniBrojFarmaceuta)
                                .SetParameter("id", pjBasic.Id)
                                .ExecuteUpdate();
                        }
                        else 
                        {
                            var ustanova = s.Query<ApotekarskaUstanova>().FirstOrDefault();
                            int ustanovaId;

                            if (ustanova == null)
                            {
                                s.CreateSQLQuery("INSERT INTO Apotekarska_ustanova DEFAULT VALUES").ExecuteUpdate();
                                s.Flush();

                                var result = s.CreateSQLQuery("SELECT MAX(ID) FROM Apotekarska_ustanova").UniqueResult();
                                ustanovaId = Convert.ToInt32(result);
                            }
                            else
                            {
                                ustanovaId = ustanova.Id;
                            }

                            string sqlInsert = @"INSERT INTO Prodajna_jedinica
                                (Broj, Ulica, Postanski_broj, Naziv, Tip, Mesto, ID_Apotekarska_ustanova, Maticni_broj_Farmaceut)
                                VALUES
                                (:broj, :ulica, :postanskiBroj, :naziv, :tip, :mesto, :ustanovaId, :farmaceut)";

                            s.CreateSQLQuery(sqlInsert)
                                .SetParameter("broj", pjBasic.Broj)
                                .SetParameter("ulica", pjBasic.Ulica)
                                .SetParameter("postanskiBroj", pjBasic.PostanskiBroj)
                                .SetParameter("naziv", pjBasic.Naziv)
                                .SetParameter("tip", pjBasic.Tip)
                                .SetParameter("mesto", pjBasic.Mesto)
                                .SetParameter("ustanovaId", ustanovaId)
                                .SetParameter("farmaceut", pjBasic.MaticniBrojFarmaceuta)
                                .ExecuteUpdate();
                        }

                        t.Commit();
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                string errorMessage = "Greška prilikom čuvanja prodajne jedinice:\n\n" + ex.Message;
                if (ex.InnerException != null)
                {
                    errorMessage += "\n\nInner Exception:\n" + ex.InnerException.Message;
                    if (ex.InnerException.InnerException != null)
                    {
                        errorMessage += "\n\nInner Inner Exception:\n" + ex.InnerException.InnerException.Message;
                    }
                }
                errorMessage += "\n\nStack Trace:\n" + ex.StackTrace;

                Console.WriteLine(errorMessage);
                return false;
            }
        }
        public static bool obrisiProdajnuJedinicu(int id)
        {
            try
            {
                using (ISession s = DataLayer.GetSession())
                {
                    using (ITransaction t = s.BeginTransaction())
                    {
                        var proveraQuery = s.CreateSQLQuery("SELECT COUNT(*) FROM Prodajna_jedinica WHERE ID = :id")
                            .SetParameter("id", id);
                        int count = Convert.ToInt32(proveraQuery.UniqueResult());

                        if (count == 0)
                        {
                            MessageBox.Show($"Prodajna jedinica sa ID {id} nije pronađena.");
                            return false;
                        }


                        string sqlStavkeRecepta = @"DELETE FROM Stavke_Recepta
                            WHERE Serijski_broj IN (SELECT Serijski_broj FROM Recept WHERE ID_Prodajna_jedinica = :id)";
                        s.CreateSQLQuery(sqlStavkeRecepta)
                            .SetParameter("id", id)
                            .ExecuteUpdate();

                        string sqlProdajaRecept = "DELETE FROM Prodaja_Recept WHERE ID_Prodajna_jedinica = :id";
                        s.CreateSQLQuery(sqlProdajaRecept)
                            .SetParameter("id", id)
                            .ExecuteUpdate();

                        string sqlRecepti = "DELETE FROM Recept WHERE ID_Prodajna_jedinica = :id";
                        s.CreateSQLQuery(sqlRecepti)
                            .SetParameter("id", id)
                            .ExecuteUpdate();

                        string sqlZalihe = "DELETE FROM Zaliha WHERE ID_Prodajna_jedinica = :id";
                        s.CreateSQLQuery(sqlZalihe)
                            .SetParameter("id", id)
                            .ExecuteUpdate();

                        string sqlKontrole = "DELETE FROM Kontrola WHERE Prodajno_mesto = :id";
                        s.CreateSQLQuery(sqlKontrole)
                            .SetParameter("id", id)
                            .ExecuteUpdate();

                        string sqlRadi = "DELETE FROM Radi WHERE ID_Prodajna_jedinica = :id";
                        s.CreateSQLQuery(sqlRadi)
                            .SetParameter("id", id)
                            .ExecuteUpdate();

                        string sqlRadnoVreme = "DELETE FROM Radno_vreme WHERE ID_Prodajna_jedinica = :id";
                        s.CreateSQLQuery(sqlRadnoVreme)
                            .SetParameter("id", id)
                            .ExecuteUpdate();

                        string sqlStandardna = "DELETE FROM Standardna_apoteka WHERE ID_Prodajna_jedinica = :id";
                        s.CreateSQLQuery(sqlStandardna)
                            .SetParameter("id", id)
                            .ExecuteUpdate();

                        string sqlSpecijalizovana = "DELETE FROM Specijalizovana WHERE ID_Prodajna_jedinica = :id";
                        s.CreateSQLQuery(sqlSpecijalizovana)
                            .SetParameter("id", id)
                            .ExecuteUpdate();

                        string sqlSaLaboratorijom = "DELETE FROM Apoteka_sa_laboratorijom WHERE ID_Prodajna_jedinica = :id";
                        s.CreateSQLQuery(sqlSaLaboratorijom)
                            .SetParameter("id", id)
                            .ExecuteUpdate();

                        string sqlProdajnaJedinica = "DELETE FROM Prodajna_jedinica WHERE ID = :id";
                        s.CreateSQLQuery(sqlProdajnaJedinica)
                            .SetParameter("id", id)
                            .ExecuteUpdate();

                        t.Commit();
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                string errorMessage = "Greška prilikom brisanja prodajne jedinice:\n\n" + ex.Message;
                if (ex.InnerException != null)
                {
                    errorMessage += "\n\nInner Exception:\n" + ex.InnerException.Message;
                }
                Console.WriteLine(ex.Message);
                return false;
            }
        }

        public static bool sacuvajRecept(ReceptBasic recept)
        {
            try
            {
                using (ISession s = DataLayer.GetSession())
                {
                    using (ITransaction t = s.BeginTransaction())
                    {
                        Recept r = new Recept();
                        r.Serijski_broj = recept.Serijski_broj;
                        r.SifraLekara = recept.SifraLekara;
                        r.Datum = recept.Datum;
                        r.Status = recept.Status;
                        r.NazivUstanove = recept.NazivUstanove;

                        if (recept.ProdajnaJedinicaId != 0)
                        {
                            r.ProdajnaJedinica = s.Get<ProdajnaJedinica>(recept.ProdajnaJedinicaId);
                        }

                        s.SaveOrUpdate(r);
                        t.Commit();
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return false;
            }
        }

        public static ReceptBasic vratiRecept(string serijskiBroj)
        {
            ReceptBasic receptBasic = null;
            try
            {
                using (ISession s = DataLayer.GetSession())
                {
                    using (ITransaction t = s.BeginTransaction())
                    {
                        Recept recept = s.Get<Recept>(serijskiBroj);
                        if (recept != null)
                        {
                            receptBasic = new ReceptBasic();
                            receptBasic.Serijski_broj = recept.Serijski_broj;
                            receptBasic.SifraLekara = recept.SifraLekara;
                            receptBasic.Datum = recept.Datum;
                            receptBasic.Status = recept.Status;
                            receptBasic.NazivUstanove = recept.NazivUstanove;
                            receptBasic.ProdajnaJedinicaId = recept.ProdajnaJedinica?.Id ?? 0;
                        }
                        t.Commit();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                throw;
            }
            return receptBasic;
        }

        public static bool obrisiRecept(string serijskiBroj)
        {
            try
            {
                using (ISession s = DataLayer.GetSession())
                {
                    using (ITransaction t = s.BeginTransaction())
                    {
                        Recept recept = s.Get<Recept>(serijskiBroj);
                        if (recept != null)
                        {
                            string sqlStavke = "DELETE FROM Stavke_Recepta WHERE Serijski_broj = :serijskiBroj";
                            s.CreateSQLQuery(sqlStavke)
                                .SetParameter("serijskiBroj", serijskiBroj)
                                .ExecuteUpdate();

                            string sqlProdaja = "DELETE FROM Prodaja_Recept WHERE Serijski_broj_Recept = :serijskiBroj";
                            s.CreateSQLQuery(sqlProdaja)
                                .SetParameter("serijskiBroj", serijskiBroj)
                                .ExecuteUpdate();

                            s.Delete(recept);
                            t.Commit();
                            return true;
                        }
                        t.Rollback();
                        return false;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Greška prilikom brisanja recepta: " + ex.Message);
                Console.WriteLine(ex.Message);
                return false;
            }
        }


        #endregion
    }
}


















