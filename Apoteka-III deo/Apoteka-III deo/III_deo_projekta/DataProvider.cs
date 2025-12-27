using System;
using System.Collections.Generic;
using System.Linq;
using III_deo_projekta.DTOs;
using III_deo_projekta.Entiteti;
using NHibernate;

namespace III_deo_projekta;

public class DataProvider
{
    private readonly ISessionFactory _sessionFactory;

    public DataProvider(ISessionFactory sessionFactory)
    {
        _sessionFactory = sessionFactory ?? throw new ArgumentNullException("sessionFactory");
    }

    private static T LoadRequired<T>(NHibernate.ISession session, object id, string notFoundMessage) where T : class
    {
        var entity = session.Get<T>(id);
        if (entity == null)
        {
            throw new KeyNotFoundException(notFoundMessage);
        }
        return entity;
    }
    public IList<ApotekarskaUstanovaDto> VratiApotekarskeUstanove()
    {
        using NHibernate.ISession session = _sessionFactory.OpenSession();
        return (from au in session.Query<ApotekarskaUstanova>()
                select new ApotekarskaUstanovaDto(au.Id, au.ProdajneJedinice.Select((ProdajnaJedinica pj) => new ProdajnaJedinicaSummaryDto(pj.Id, pj.Naziv, pj.Tip, pj.Mesto, pj.Ulica, pj.Broj, pj.PostanskiBroj, (pj.ApotekarskaUstanova != null) ? ((int?)pj.ApotekarskaUstanova.Id) : ((int?)null), pj.OdgovorniFarmaceut!.MaticniBroj)).ToList())).ToList();
    }

    public IList<ProdajnaJedinicaSummaryDto> VratiProdajneJedinice()
    {
        using NHibernate.ISession session = _sessionFactory.OpenSession();
        return (from pj in session.Query<ProdajnaJedinica>()
                select new ProdajnaJedinicaSummaryDto(pj.Id, pj.Naziv, pj.Tip, pj.Mesto, pj.Ulica, pj.Broj, pj.PostanskiBroj, (pj.ApotekarskaUstanova != null) ? ((int?)pj.ApotekarskaUstanova.Id) : ((int?)null), pj.OdgovorniFarmaceut!.MaticniBroj)).ToList();
    }

    public ProdajnaJedinicaDetailsDto? VratiProdajnuJedinicu(int id)
    {
        using NHibernate.ISession session = _sessionFactory.OpenSession();
        ProdajnaJedinica? prodajnaJedinica = (from p in session.Query<ProdajnaJedinica>()
                                              where p.Id == id
                                              select p).FirstOrDefault();
        if (prodajnaJedinica == null)
        {
            return null;
        }
        return new ProdajnaJedinicaDetailsDto(prodajnaJedinica.Id, prodajnaJedinica.Naziv, prodajnaJedinica.Tip, prodajnaJedinica.Mesto, prodajnaJedinica.Ulica, prodajnaJedinica.Broj, prodajnaJedinica.PostanskiBroj, prodajnaJedinica.ApotekarskaUstanova?.Id, prodajnaJedinica.OdgovorniFarmaceut!.MaticniBroj, prodajnaJedinica.RadnoVreme.Select((RadnoVreme rv) => new RadnoVremeDto(rv.Id, rv.DanUNedelji, rv.VremeOd, rv.VremeDo)).ToList(), prodajnaJedinica.Zalihe.Select((Zaliha z) => new ZalihaSummaryDto(z.Id, z.Lek.KomercijalniNaziv, z.KolicinaNaStanju, z.DatumPoslednjeIsporuke, z.OdgovornaOsoba!.MaticniBroj)).ToList(), prodajnaJedinica.Kontrole.Select((Kontrola k) => new KontrolaSummaryDto(k.Id, k.Datum, k.Menadzer.MaticniBroj)).ToList(), prodajnaJedinica.Recepti.Select((Recept r) => new ReceptSummaryDto(r.Serijski_broj, r.Datum, r.Status)).ToList());
    }

    public int KreirajProdajnuJedinicu(ProdajnaJedinicaUpsertDto dto)
    {
        using NHibernate.ISession session = _sessionFactory.OpenSession();
        using NHibernate.ITransaction transaction = session.BeginTransaction();
        try
        {
            ApotekarskaUstanova apotekarskaUstanova = LoadRequired<ApotekarskaUstanova>(session, dto.ApotekarskaUstanovaId, $"Apotekarska ustanova sa ID {dto.ApotekarskaUstanovaId} ne postoji.");
            ProdajnaJedinica prodajnaJedinica = new ProdajnaJedinica
            {
                Naziv = dto.Naziv,
                Tip = dto.Tip,
                Mesto = dto.Mesto,
                Ulica = dto.Ulica,
                Broj = dto.Broj,
                PostanskiBroj = dto.PostanskiBroj,
                ApotekarskaUstanova = apotekarskaUstanova,
                OdgovorniFarmaceut = LoadRequired<Farmaceut>(session, dto.OdgovorniFarmaceutMaticniBroj, $"Farmaceut sa maticnim brojem {dto.OdgovorniFarmaceutMaticniBroj} ne postoji.")
            };
            session.Save(prodajnaJedinica);
            transaction.Commit();
            return prodajnaJedinica.Id;
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    public void AzurirajProdajnuJedinicu(int id, ProdajnaJedinicaUpsertDto dto)
    {
        using NHibernate.ISession session = _sessionFactory.OpenSession();
        using NHibernate.ITransaction transaction = session.BeginTransaction();
        try
        {
            ProdajnaJedinica prodajnaJedinica = LoadRequired<ProdajnaJedinica>(session, id, $"Prodajna jedinica sa ID {id} ne postoji.");
            prodajnaJedinica.Naziv = dto.Naziv;
            prodajnaJedinica.Tip = dto.Tip;
            prodajnaJedinica.Mesto = dto.Mesto;
            prodajnaJedinica.Ulica = dto.Ulica;
            prodajnaJedinica.Broj = dto.Broj;
            prodajnaJedinica.PostanskiBroj = dto.PostanskiBroj;
            prodajnaJedinica.ApotekarskaUstanova = LoadRequired<ApotekarskaUstanova>(session, dto.ApotekarskaUstanovaId, $"Apotekarska ustanova sa ID {dto.ApotekarskaUstanovaId} ne postoji.");
            prodajnaJedinica.OdgovorniFarmaceut = LoadRequired<Farmaceut>(session, dto.OdgovorniFarmaceutMaticniBroj, $"Farmaceut sa maticnim brojem {dto.OdgovorniFarmaceutMaticniBroj} ne postoji.");
            session.Update(prodajnaJedinica);
            transaction.Commit();
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    public void ObrisiProdajnuJedinicu(int id)
    {
        using NHibernate.ISession session = _sessionFactory.OpenSession();
        using NHibernate.ITransaction transaction = session.BeginTransaction();
        try
        {
            ProdajnaJedinica prodajnaJedinica = LoadRequired<ProdajnaJedinica>(session, id, $"Prodajna jedinica sa ID {id} ne postoji.");
            session.Delete(prodajnaJedinica);
            transaction.Commit();
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    public IList<RadnoVremeDto> VratiRadnaVremena(int prodajnaJedinicaId)
    {
        using NHibernate.ISession session = _sessionFactory.OpenSession();
        LoadRequired<ProdajnaJedinica>(session, prodajnaJedinicaId, $"Prodajna jedinica sa ID {prodajnaJedinicaId} ne postoji.");
        return (from rv in session.Query<RadnoVreme>()
                where rv.ProdajnaJedinica.Id == prodajnaJedinicaId
                select new RadnoVremeDto(rv.Id, rv.DanUNedelji, rv.VremeOd, rv.VremeDo)).ToList();
    }

    public int DodajRadnoVreme(int prodajnaJedinicaId, RadnoVremeUpsertDto dto)
    {
        using NHibernate.ISession session = _sessionFactory.OpenSession();
        using NHibernate.ITransaction transaction = session.BeginTransaction();
        try
        {
            ProdajnaJedinica prodajnaJedinica = LoadRequired<ProdajnaJedinica>(session, prodajnaJedinicaId, $"Prodajna jedinica sa ID {prodajnaJedinicaId} ne postoji.");
            RadnoVreme radnoVreme = new RadnoVreme
            {
                DanUNedelji = dto.DanUNedelji,
                VremeOd = dto.VremeOd,
                VremeDo = dto.VremeDo,
                ProdajnaJedinica = prodajnaJedinica
            };
            session.Save(radnoVreme);
            transaction.Commit();
            return radnoVreme.Id;
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    public void ObrisiRadnoVreme(int radnoVremeId)
    {
        using NHibernate.ISession session = _sessionFactory.OpenSession();
        using NHibernate.ITransaction transaction = session.BeginTransaction();
        try
        {
            RadnoVreme radnoVreme = LoadRequired<RadnoVreme>(session, radnoVremeId, $"Radno vreme sa ID {radnoVremeId} ne postoji.");
            session.Delete(radnoVreme);
            transaction.Commit();
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    public IList<ZalihaDetailsDto> VratiZalihe(int prodajnaJedinicaId)
    {
        using NHibernate.ISession session = _sessionFactory.OpenSession();
        LoadRequired<ProdajnaJedinica>(session, prodajnaJedinicaId, $"Prodajna jedinica sa ID {prodajnaJedinicaId} ne postoji.");
        return (from z in session.Query<Zaliha>()
                where z.ProdajnaJedinica.Id == prodajnaJedinicaId
                select new ZalihaDetailsDto(z.Id, z.Lek.KomercijalniNaziv, z.KolicinaNaStanju, z.DatumPoslednjeIsporuke, z.OdgovornaOsoba!.MaticniBroj, z.ProdajnaJedinica.Id)).ToList();
    }

    public int KreirajZalihu(ZalihaUpsertDto dto)
    {
        using NHibernate.ISession session = _sessionFactory.OpenSession();
        using NHibernate.ITransaction transaction = session.BeginTransaction();
        try
        {
            Lek lek = LoadRequired<Lek>(session, dto.LekKomercijalniNaziv, $"Lek sa komercijalnim nazivom {dto.LekKomercijalniNaziv} ne postoji.");
            ProdajnaJedinica prodajnaJedinica = LoadRequired<ProdajnaJedinica>(session, dto.ProdajnaJedinicaId, $"Prodajna jedinica sa ID {dto.ProdajnaJedinicaId} ne postoji.");
            Zaliha zaliha = new Zaliha
            {
                Lek = lek,
                KolicinaNaStanju = dto.KolicinaNaStanju,
                DatumPoslednjeIsporuke = dto.DatumPoslednjeIsporuke,
                ProdajnaJedinica = prodajnaJedinica,
                OdgovornaOsoba = LoadRequired<Magacioner>(session, dto.MagacionerMaticniBroj, $"Magacioner sa maticnim brojem {dto.MagacionerMaticniBroj} ne postoji.")
            };
            session.Save(zaliha);
            transaction.Commit();
            return zaliha.Id;
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    public void AzurirajZalihu(int zalihaId, ZalihaUpsertDto dto)
    {
        using NHibernate.ISession session = _sessionFactory.OpenSession();
        using NHibernate.ITransaction transaction = session.BeginTransaction();
        try
        {
            Zaliha zaliha = LoadRequired<Zaliha>(session, zalihaId, $"Zaliha sa ID {zalihaId} ne postoji.");
            zaliha.Lek = LoadRequired<Lek>(session, dto.LekKomercijalniNaziv, $"Lek sa komercijalnim nazivom {dto.LekKomercijalniNaziv} ne postoji.");
            zaliha.KolicinaNaStanju = dto.KolicinaNaStanju;
            zaliha.DatumPoslednjeIsporuke = dto.DatumPoslednjeIsporuke;
            zaliha.ProdajnaJedinica = LoadRequired<ProdajnaJedinica>(session, dto.ProdajnaJedinicaId, $"Prodajna jedinica sa ID {dto.ProdajnaJedinicaId} ne postoji.");
            zaliha.OdgovornaOsoba = LoadRequired<Magacioner>(session, dto.MagacionerMaticniBroj, $"Magacioner sa maticnim brojem {dto.MagacionerMaticniBroj} ne postoji.");
            session.Update(zaliha);
            transaction.Commit();
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    public void ObrisiZalihu(int zalihaId)
    {
        using NHibernate.ISession session = _sessionFactory.OpenSession();
        using NHibernate.ITransaction transaction = session.BeginTransaction();
        try
        {
            Zaliha zaliha = LoadRequired<Zaliha>(session, zalihaId, $"Zaliha sa ID {zalihaId} ne postoji.");
            session.Delete(zaliha);
            transaction.Commit();
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    public IList<KontrolaDetailsDto> VratiKontrole(int prodajnaJedinicaId)
    {
        using NHibernate.ISession session = _sessionFactory.OpenSession();
        LoadRequired<ProdajnaJedinica>(session, prodajnaJedinicaId, $"Prodajna jedinica sa ID {prodajnaJedinicaId} ne postoji.");
        return (from k in session.Query<Kontrola>()
                where k.ProdajnaJedinica.Id == prodajnaJedinicaId
                select new KontrolaDetailsDto(k.Id, k.Datum, k.Menadzer.MaticniBroj, k.ProdajnaJedinica.Id)).ToList();
    }

    public int KreirajKontrolu(KontrolaUpsertDto dto)
    {
        using NHibernate.ISession session = _sessionFactory.OpenSession();
        using NHibernate.ITransaction transaction = session.BeginTransaction();
        try
        {
            Kontrola kontrola = new Kontrola
            {
                Datum = dto.Datum,
                Menadzer = LoadRequired<Menadzer>(session, dto.MenadzerMaticniBroj, $"Menadzer sa maticnim brojem {dto.MenadzerMaticniBroj} ne postoji."),
                ProdajnaJedinica = LoadRequired<ProdajnaJedinica>(session, dto.ProdajnaJedinicaId, $"Prodajna jedinica sa ID {dto.ProdajnaJedinicaId} ne postoji.")
            };
            session.Save(kontrola);
            transaction.Commit();
            return kontrola.Id;
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    public void AzurirajKontrolu(int kontrolaId, KontrolaUpsertDto dto)
    {
        using NHibernate.ISession session = _sessionFactory.OpenSession();
        using NHibernate.ITransaction transaction = session.BeginTransaction();
        try
        {
            Kontrola kontrola = LoadRequired<Kontrola>(session, kontrolaId, $"Kontrola sa ID {kontrolaId} ne postoji.");
            kontrola.Datum = dto.Datum;
            kontrola.Menadzer = LoadRequired<Menadzer>(session, dto.MenadzerMaticniBroj, $"Menadzer sa maticnim brojem {dto.MenadzerMaticniBroj} ne postoji.");
            kontrola.ProdajnaJedinica = LoadRequired<ProdajnaJedinica>(session, dto.ProdajnaJedinicaId, $"Prodajna jedinica sa ID {dto.ProdajnaJedinicaId} ne postoji.");
            session.Update(kontrola);
            transaction.Commit();
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    public void ObrisiKontrolu(int kontrolaId)
    {
        using NHibernate.ISession session = _sessionFactory.OpenSession();
        using NHibernate.ITransaction transaction = session.BeginTransaction();
        try
        {
            Kontrola kontrola = LoadRequired<Kontrola>(session, kontrolaId, $"Kontrola sa ID {kontrolaId} ne postoji.");
            session.Delete(kontrola);
            transaction.Commit();
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    public IList<LekSummaryDto> VratiLekove()
    {
        using NHibernate.ISession session = _sessionFactory.OpenSession();
        return (from l in session.Query<Lek>()
                select new LekSummaryDto(l.KomercijalniNaziv, l.HemijskiNaziv, l.Dejstvo, l.Proizvodjac!.Id)).ToList();
    }

    public LekDetailsDto? VratiLek(string komercijalniNaziv)
    {
        using NHibernate.ISession session = _sessionFactory.OpenSession();
        Lek lek = session.Get<Lek>(komercijalniNaziv);
        if (lek == null)
        {
            return null;
        }
        return new LekDetailsDto(lek.KomercijalniNaziv, lek.HemijskiNaziv, lek.Dejstvo, (lek.Proizvodjac != null) ? new ProizvodjacDto(lek.Proizvodjac.Id, lek.Proizvodjac.Zemlja) : null, lek.ObliciPakovanja.Select((OblikPakovanja op) => new OblikPakovanjaDto(op.Id, op.RokTrajanja, op.NacinCuvanja, op.Ambalaza, op.VelicinaPakovanja, op.KolicinaAktivneSupstance, op.JedinicaMere)).ToList());
    }

    public void KreirajLek(LekUpsertDto dto)
    {
        using NHibernate.ISession session = _sessionFactory.OpenSession();
        using NHibernate.ITransaction transaction = session.BeginTransaction();
        try
        {
            Lek lek = new Lek
            {
                KomercijalniNaziv = dto.KomercijalniNaziv,
                HemijskiNaziv = dto.HemijskiNaziv,
                Dejstvo = dto.Dejstvo,
                Proizvodjac = LoadRequired<Proizvodjac>(session, dto.ProizvodjacId, $"Proizvodjac sa ID {dto.ProizvodjacId} ne postoji.")
            };
            session.Save(lek);
            transaction.Commit();
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    public void AzurirajLek(string komercijalniNaziv, LekUpsertDto dto)
    {
        using NHibernate.ISession session = _sessionFactory.OpenSession();
        using NHibernate.ITransaction transaction = session.BeginTransaction();
        try
        {
            Lek lek = session.Get<Lek>(komercijalniNaziv);
            if (lek == null)
            {
                throw new KeyNotFoundException("Lek sa komercijalnim nazivom " + komercijalniNaziv + " ne postoji.");
            }
            lek.HemijskiNaziv = dto.HemijskiNaziv;
            lek.Dejstvo = dto.Dejstvo;
            lek.Proizvodjac = LoadRequired<Proizvodjac>(session, dto.ProizvodjacId, $"Proizvodjac sa ID {dto.ProizvodjacId} ne postoji.");
            session.Update(lek);
            transaction.Commit();
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    public void ObrisiLek(string komercijalniNaziv)
    {
        using NHibernate.ISession session = _sessionFactory.OpenSession();
        using NHibernate.ITransaction transaction = session.BeginTransaction();
        try
        {
            Lek lek = LoadRequired<Lek>(session, komercijalniNaziv, $"Lek sa komercijalnim nazivom {komercijalniNaziv} ne postoji.");
            session.Delete(lek);
            transaction.Commit();
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    public int DodajOblikPakovanja(string komercijalniNazivLek, OblikPakovanjaUpsertDto dto)
    {
        using NHibernate.ISession session = _sessionFactory.OpenSession();
        using NHibernate.ITransaction transaction = session.BeginTransaction();
        try
        {
            Lek lek = LoadRequired<Lek>(session, komercijalniNazivLek, $"Lek sa komercijalnim nazivom {komercijalniNazivLek} ne postoji.");
            OblikPakovanja oblikPakovanja = new OblikPakovanja
            {
                RokTrajanja = dto.RokTrajanja,
                NacinCuvanja = dto.NacinCuvanja,
                Ambalaza = dto.Ambalaza,
                VelicinaPakovanja = dto.VelicinaPakovanja,
                KolicinaAktivneSupstance = dto.KolicinaAktivneSupstance,
                JedinicaMere = dto.JedinicaMere,
                Lek = lek
            };
            session.Save(oblikPakovanja);
            transaction.Commit();
            return oblikPakovanja.Id;
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    public void AzurirajOblikPakovanja(int oblikPakovanjaId, OblikPakovanjaUpsertDto dto)
    {
        using NHibernate.ISession session = _sessionFactory.OpenSession();
        using NHibernate.ITransaction transaction = session.BeginTransaction();
        try
        {
            OblikPakovanja oblikPakovanja = LoadRequired<OblikPakovanja>(session, oblikPakovanjaId, $"Oblik pakovanja sa ID {oblikPakovanjaId} ne postoji.");
            oblikPakovanja.RokTrajanja = dto.RokTrajanja;
            oblikPakovanja.NacinCuvanja = dto.NacinCuvanja;
            oblikPakovanja.Ambalaza = dto.Ambalaza;
            oblikPakovanja.VelicinaPakovanja = dto.VelicinaPakovanja;
            oblikPakovanja.KolicinaAktivneSupstance = dto.KolicinaAktivneSupstance;
            oblikPakovanja.JedinicaMere = dto.JedinicaMere;
            session.Update(oblikPakovanja);
            transaction.Commit();
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    public void ObrisiOblikPakovanja(int oblikPakovanjaId)
    {
        using NHibernate.ISession session = _sessionFactory.OpenSession();
        using NHibernate.ITransaction transaction = session.BeginTransaction();
        try
        {
            OblikPakovanja oblikPakovanja = LoadRequired<OblikPakovanja>(session, oblikPakovanjaId, $"Oblik pakovanja sa ID {oblikPakovanjaId} ne postoji.");
            session.Delete(oblikPakovanja);
            transaction.Commit();
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    public IList<ProizvodjacDto> VratiProizvodjace()
    {
        using NHibernate.ISession session = _sessionFactory.OpenSession();
        return (from p in session.Query<Proizvodjac>()
                select new ProizvodjacDto(p.Id, p.Zemlja)).ToList();
    }

    public ProizvodjacDto? VratiProizvodjaca(int id)
    {
        using NHibernate.ISession session = _sessionFactory.OpenSession();
        Proizvodjac proizvodjac = session.Get<Proizvodjac>(id);
        return (proizvodjac != null) ? new ProizvodjacDto(proizvodjac.Id, proizvodjac.Zemlja) : null;
    }

    public int KreirajProizvodjaca(ProizvodjacUpsertDto dto)
    {
        using NHibernate.ISession session = _sessionFactory.OpenSession();
        using NHibernate.ITransaction transaction = session.BeginTransaction();
        try
        {
            Proizvodjac proizvodjac = new Proizvodjac
            {
                Zemlja = dto.Zemlja
            };
            session.Save(proizvodjac);
            transaction.Commit();
            return proizvodjac.Id;
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    public void AzurirajProizvodjaca(int id, ProizvodjacUpsertDto dto)
    {
        using NHibernate.ISession session = _sessionFactory.OpenSession();
        using NHibernate.ITransaction transaction = session.BeginTransaction();
        try
        {
            Proizvodjac proizvodjac = LoadRequired<Proizvodjac>(session, id, $"Proizvodjac sa ID {id} ne postoji.");
            proizvodjac.Zemlja = dto.Zemlja;
            session.Update(proizvodjac);
            transaction.Commit();
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    public void ObrisiProizvodjaca(int id)
    {
        using NHibernate.ISession session = _sessionFactory.OpenSession();
        using NHibernate.ITransaction transaction = session.BeginTransaction();
        try
        {
            Proizvodjac proizvodjac = LoadRequired<Proizvodjac>(session, id, $"Proizvodjac sa ID {id} ne postoji.");
            session.Delete(proizvodjac);
            transaction.Commit();
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    public IList<DistributerDto> VratiDistributere()
    {
        using NHibernate.ISession session = _sessionFactory.OpenSession();
        return (from d in session.Query<Distributer>()
                select new DistributerDto(d.Id)).ToList();
    }

    public IList<ZaposleniSummaryDto> VratiZaposlene()
    {
        using NHibernate.ISession session = _sessionFactory.OpenSession();
        return (from z in session.Query<Zaposleni>()
                select new ZaposleniSummaryDto(z.MaticniBroj, z.Ime, z.Prezime, z.DatumRodjenja, z.DatumZaposlenja, z.TipPosla)).ToList();
    }

    public ZaposleniDetailsDto? VratiZaposlenog(string maticniBroj)
    {
        using NHibernate.ISession session = _sessionFactory.OpenSession();
        Zaposleni zaposleni = session.Get<Zaposleni>(maticniBroj);
        if (zaposleni == null)
        {
            return null;
        }
        Tehnicar tehnicar = session.Get<Tehnicar>(maticniBroj);
        Menadzer menadzer = session.Get<Menadzer>(maticniBroj);
        Magacioner magacioner = session.Get<Magacioner>(maticniBroj);
        Farmaceut farmaceut = session.Get<Farmaceut>(maticniBroj);
        return new ZaposleniDetailsDto(zaposleni.MaticniBroj, zaposleni.Ime, zaposleni.Prezime, zaposleni.DatumRodjenja, zaposleni.Telefon, zaposleni.Adresa, zaposleni.DatumZaposlenja, zaposleni.TipPosla, tehnicar != null, menadzer != null, magacioner != null, (farmaceut != null) ? new FarmaceutInfoDto(farmaceut.DatumDiplomiranja, farmaceut.BrojLicence, farmaceut.DatumObnove, farmaceut.Specijalnost) : null, zaposleni.RasporedRada.Select((RasporedRada rr) => new RasporedRadaDto(rr.Smena, rr.ProdajnaJedinica.Id)).ToList());
    }

    public void KreirajZaposlenog(ZaposleniUpsertDto dto)
    {
        using NHibernate.ISession session = _sessionFactory.OpenSession();
        using NHibernate.ITransaction transaction = session.BeginTransaction();
        try
        {
            Zaposleni zaposleni = new Zaposleni
            {
                MaticniBroj = dto.MaticniBroj,
                Ime = dto.Ime,
                Prezime = dto.Prezime,
                DatumRodjenja = dto.DatumRodjenja,
                Telefon = dto.Telefon,
                Adresa = dto.Adresa,
                DatumZaposlenja = dto.DatumZaposlenja,
                TipPosla = dto.TipPosla
            };
            session.Save(zaposleni);

            string tipPosla = dto.TipPosla?.Trim().ToLower();

            switch (tipPosla)
            {
                case "farmaceut":
                    if (dto.Farmaceut == null)
                    {
                        throw new ArgumentException("Podaci za farmaceuta su obavezni kada je tip posla 'Farmaceut'.");
                    }

                    Farmaceut farmaceut = new Farmaceut
                    {
                        MaticniBroj = dto.MaticniBroj,
                        DatumDiplomiranja = dto.Farmaceut.DatumDiplomiranja,
                        BrojLicence = dto.Farmaceut.BrojLicence,
                        DatumObnove = dto.Farmaceut.DatumObnoveLicence,
                        Specijalnost = dto.Farmaceut.Specijalnost,
                        Zaposleni = zaposleni
                    };
                    session.Save(farmaceut);
                    break;

                case "magacioner":
                    Magacioner magacioner = new Magacioner
                    {
                        MaticniBroj = dto.MaticniBroj,
                        Zaposleni = zaposleni
                    };
                    session.Save(magacioner);
                    break;

                case "tehnicar":
                    Tehnicar tehnicar = new Tehnicar
                    {
                        MaticniBroj = dto.MaticniBroj,
                        Zaposleni = zaposleni
                    };
                    session.Save(tehnicar);
                    break;

                case "menadzer":
                case "menadžer":
                    Menadzer menadzer = new Menadzer
                    {
                        MaticniBroj = dto.MaticniBroj,
                        Zaposleni = zaposleni
                    };
                    session.Save(menadzer);
                    break;

                default:
                    throw new ArgumentException($"Nepoznat tip posla: '{dto.TipPosla}'. Dozvoljeni tipovi su: Farmaceut, Magacioner, Tehnicar, Menadzer.");
            }

            transaction.Commit();
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    public void AzurirajZaposlenog(string maticniBroj, ZaposleniUpsertDto dto)
    {
        using NHibernate.ISession session = _sessionFactory.OpenSession();
        using NHibernate.ITransaction transaction = session.BeginTransaction();
        try
        {
            Zaposleni zaposleni = session.Get<Zaposleni>(maticniBroj);
            if (zaposleni == null)
            {
                throw new KeyNotFoundException($"Zaposleni sa maticnim brojem '{maticniBroj}' ne postoji.");
            }

            string stariTipPosla = zaposleni.TipPosla?.Trim().ToLower();
            string noviTipPosla = dto.TipPosla?.Trim().ToLower();

            zaposleni.Ime = dto.Ime;
            zaposleni.Prezime = dto.Prezime;
            zaposleni.DatumRodjenja = dto.DatumRodjenja;
            zaposleni.Telefon = dto.Telefon;
            zaposleni.Adresa = dto.Adresa;
            zaposleni.DatumZaposlenja = dto.DatumZaposlenja;
            zaposleni.TipPosla = dto.TipPosla;
            session.Update(zaposleni);

            if (stariTipPosla != noviTipPosla)
            {
                ObrisiSpecijalizovanogZaposlenog(session, maticniBroj, stariTipPosla);
            }

            switch (noviTipPosla)
            {
                case "farmaceut":
                    if (dto.Farmaceut == null)
                    {
                        throw new ArgumentException("Podaci za farmaceuta su obavezni kada je tip posla 'Farmaceut'.");
                    }

                    Farmaceut farmaceut = session.Get<Farmaceut>(maticniBroj);
                    if (farmaceut != null)
                    {
                        farmaceut.DatumDiplomiranja = dto.Farmaceut.DatumDiplomiranja;
                        farmaceut.BrojLicence = dto.Farmaceut.BrojLicence;
                        farmaceut.DatumObnove = dto.Farmaceut.DatumObnoveLicence;
                        farmaceut.Specijalnost = dto.Farmaceut.Specijalnost;
                        session.Update(farmaceut);
                    }
                    else
                    {
                        Farmaceut noviFarmaceut = new Farmaceut
                        {
                            MaticniBroj = maticniBroj,
                            DatumDiplomiranja = dto.Farmaceut.DatumDiplomiranja,
                            BrojLicence = dto.Farmaceut.BrojLicence,
                            DatumObnove = dto.Farmaceut.DatumObnoveLicence,
                            Specijalnost = dto.Farmaceut.Specijalnost,
                            Zaposleni = zaposleni
                        };
                        session.Save(noviFarmaceut);
                    }
                    break;

                case "magacioner":
                    Magacioner magacioner = session.Get<Magacioner>(maticniBroj);
                    if (magacioner == null)
                    {
                        magacioner = new Magacioner
                        {
                            MaticniBroj = maticniBroj,
                            Zaposleni = zaposleni
                        };
                        session.Save(magacioner);
                    }
                    break;

                case "tehnicar":
                    Tehnicar tehnicar = session.Get<Tehnicar>(maticniBroj);
                    if (tehnicar == null)
                    {
                        tehnicar = new Tehnicar
                        {
                            MaticniBroj = maticniBroj,
                            Zaposleni = zaposleni
                        };
                        session.Save(tehnicar);
                    }
                    break;

                case "menadzer":
                case "menadžer":
                    Menadzer menadzer = session.Get<Menadzer>(maticniBroj);
                    if (menadzer == null)
                    {
                        menadzer = new Menadzer
                        {
                            MaticniBroj = maticniBroj,
                            Zaposleni = zaposleni
                        };
                        session.Save(menadzer);
                    }
                    break;

                default:
                    throw new ArgumentException($"Nepoznat tip posla: '{dto.TipPosla}'. Dozvoljeni tipovi su: Farmaceut, Magacioner, Tehnicar, Menadzer.");
            }

            transaction.Commit();
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    public void ObrisiZaposlenog(string maticniBroj)
    {
        using NHibernate.ISession session = _sessionFactory.OpenSession();
        using NHibernate.ITransaction transaction = session.BeginTransaction();
        try
        {
            Zaposleni zaposleni = session.Get<Zaposleni>(maticniBroj);
            if (zaposleni == null)
            {
                throw new KeyNotFoundException($"Zaposleni sa maticnim brojem '{maticniBroj}' ne postoji.");
            }

            string tipPosla = zaposleni.TipPosla?.Trim().ToLower();
            ObrisiSpecijalizovanogZaposlenog(session, maticniBroj, tipPosla);

            session.Delete(zaposleni);

            transaction.Commit();
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    private void ObrisiSpecijalizovanogZaposlenog(NHibernate.ISession session, string maticniBroj, string? tipPosla)
    {
        if (string.IsNullOrWhiteSpace(tipPosla))
            return;

        switch (tipPosla)
        {
            case "farmaceut":
                Farmaceut farmaceut = session.Get<Farmaceut>(maticniBroj);
                if (farmaceut != null)
                    session.Delete(farmaceut);
                break;

            case "magacioner":
                Magacioner magacioner = session.Get<Magacioner>(maticniBroj);
                if (magacioner != null)
                    session.Delete(magacioner);
                break;

            case "tehnicar":
                Tehnicar tehnicar = session.Get<Tehnicar>(maticniBroj);
                if (tehnicar != null)
                    session.Delete(tehnicar);
                break;

            case "menadzer":
            case "menadžer":
                Menadzer menadzer = session.Get<Menadzer>(maticniBroj);
                if (menadzer != null)
                    session.Delete(menadzer);
                break;
        }
    }

    public void DodajIliAzurirajRasporedRada(string maticniBrojZaposlenog, RasporedRadaUpsertDto dto)
    {
        using NHibernate.ISession session = _sessionFactory.OpenSession();
        using NHibernate.ITransaction transaction = session.BeginTransaction();
        try
        {
            Zaposleni zaposleni = LoadRequired<Zaposleni>(session, maticniBrojZaposlenog, $"Zaposleni sa maticnim brojem {maticniBrojZaposlenog} ne postoji.");
            ProdajnaJedinica prodajnaJedinica = LoadRequired<ProdajnaJedinica>(session, dto.ProdajnaJedinicaId, $"Prodajna jedinica sa ID {dto.ProdajnaJedinicaId} ne postoji.");
            RasporedRada? rasporedRada = zaposleni.RasporedRada.FirstOrDefault((RasporedRada rr) => rr.ProdajnaJedinica.Id == dto.ProdajnaJedinicaId);
            if (rasporedRada != null)
            {
                rasporedRada.Smena = dto.Smena;
                session.Update(rasporedRada);
            }
            else
            {
                RasporedRada rasporedRada2 = new RasporedRada
                {
                    Smena = dto.Smena,
                    Zaposleni = zaposleni,
                    ProdajnaJedinica = prodajnaJedinica
                };
                zaposleni.RasporedRada.Add(rasporedRada2);
                session.Save(rasporedRada2);
            }
            transaction.Commit();
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    public void ObrisiRasporedRada(string maticniBrojZaposlenog, int prodajnaJedinicaId)
    {
        using NHibernate.ISession session = _sessionFactory.OpenSession();
        using NHibernate.ITransaction transaction = session.BeginTransaction();
        try
        {
            Zaposleni zaposleni = LoadRequired<Zaposleni>(session, maticniBrojZaposlenog, $"Zaposleni sa maticnim brojem {maticniBrojZaposlenog} ne postoji.");
            RasporedRada? rasporedRada = zaposleni.RasporedRada.FirstOrDefault((RasporedRada rr) => rr.ProdajnaJedinica.Id == prodajnaJedinicaId);
            if (rasporedRada == null)
            {
                throw new KeyNotFoundException($"Raspored rada ne postoji za zaposlenog {maticniBrojZaposlenog} i prodajnu jedinicu {prodajnaJedinicaId}.");
            }
            zaposleni.RasporedRada.Remove(rasporedRada);
            session.Delete(rasporedRada);
            transaction.Commit();
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    public IList<ReceptSummaryDto> VratiRecepte()
    {
        using NHibernate.ISession session = _sessionFactory.OpenSession();
        return (from r in session.Query<Recept>()
                select new ReceptSummaryDto(r.Serijski_broj, r.Datum, r.Status)).ToList();
    }

    public ReceptDetailsDto? VratiRecept(string serijskiBroj)
    {
        using NHibernate.ISession session = _sessionFactory.OpenSession();
        Recept recept = session.Get<Recept>(serijskiBroj);
        if (recept == null)
        {
            return null;
        }
        return new ReceptDetailsDto(recept.Serijski_broj, recept.SifraLekara, recept.Datum, recept.Status, recept.NazivUstanove, recept.ProdajnaJedinica.Id, recept.Stavke.Select((StavkaRecepta s) => new StavkaReceptaDto(s.Id, s.Kolicina, s.PreporucenaDoza, s.Lek.KomercijalniNaziv, s.OblikPakovanja.Id)).ToList());
    }

    public void SacuvajRecept(ReceptUpsertDto dto)
    {
        using NHibernate.ISession session = _sessionFactory.OpenSession();
        using NHibernate.ITransaction transaction = session.BeginTransaction();
        try
        {
            ProdajnaJedinica prodajnaJedinica = LoadRequired<ProdajnaJedinica>(session, dto.ProdajnaJedinicaId, $"Prodajna jedinica sa ID {dto.ProdajnaJedinicaId} ne postoji.");
            Recept recept = session.Get<Recept>(dto.SerijskiBroj);
            if (recept != null)
            {
                recept.SifraLekara = dto.SifraLekara;
                recept.Datum = dto.Datum;
                recept.Status = dto.Status;
                recept.NazivUstanove = dto.NazivUstanove;
                recept.ProdajnaJedinica = prodajnaJedinica;
                foreach (StavkaRecepta item in recept.Stavke.ToList())
                {
                    session.Delete(item);
                }
                recept.Stavke.Clear();
                session.Update(recept);
            }
            else
            {
                recept = new Recept
                {
                    Serijski_broj = dto.SerijskiBroj,
                    SifraLekara = dto.SifraLekara,
                    Datum = dto.Datum,
                    Status = dto.Status,
                    NazivUstanove = dto.NazivUstanove,
                    ProdajnaJedinica = prodajnaJedinica
                };
                session.Save(recept);
            }

            foreach (StavkaReceptaUpsertDto stavkaDto in dto.Stavke)
            {
                Lek lek = LoadRequired<Lek>(session, stavkaDto.LekKomercijalniNaziv, $"Lek sa komercijalnim nazivom {stavkaDto.LekKomercijalniNaziv} ne postoji.");
                OblikPakovanja oblikPakovanja = LoadRequired<OblikPakovanja>(session, stavkaDto.OblikPakovanjaId, $"Oblik pakovanja sa ID {stavkaDto.OblikPakovanjaId} ne postoji.");

                StavkaRecepta stavka = new StavkaRecepta
                {
                    Kolicina = stavkaDto.Kolicina,
                    PreporucenaDoza = stavkaDto.PreporucenaDoza,
                    Recept = recept,
                    Lek = lek,
                    OblikPakovanja = oblikPakovanja
                };
                recept.Stavke.Add(stavka);
                session.Save(stavka);
            }

            transaction.Commit();
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    public void ObrisiRecept(string serijskiBroj)
    {
        using NHibernate.ISession session = _sessionFactory.OpenSession();
        using NHibernate.ITransaction transaction = session.BeginTransaction();
        try
        {
            Recept recept = LoadRequired<Recept>(session, serijskiBroj, $"Recept sa serijskim brojem {serijskiBroj} ne postoji.");
            session.Delete(recept);
            transaction.Commit();
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }
}










