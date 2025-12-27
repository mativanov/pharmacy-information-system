using FluentNHibernate.Mapping;
using III_deo_projekta.Entiteti;

namespace III_deo_projekta.Mapiranja
{
    public class ProdajnaJedinicaMapiranje : ClassMap<ProdajnaJedinica>
    {
        public ProdajnaJedinicaMapiranje()
        {
            Table("Prodajna_jedinica");

            Id(x => x.Id, "ID").GeneratedBy.TriggerIdentity();

            Map(x => x.Broj, "Broj");
            Map(x => x.Ulica, "Ulica");
            Map(x => x.PostanskiBroj, "Postanski_broj");
            Map(x => x.Naziv, "Naziv");
            Map(x => x.Tip, "Tip");
            Map(x => x.Mesto, "Mesto");

            References(x => x.OdgovorniFarmaceut, "Maticni_broj_Farmaceut");
            References(x => x.ApotekarskaUstanova, "ID_Apotekarska_ustanova");

            HasMany(x => x.Zalihe)
                .KeyColumn("ID_Prodajna_jedinica")
                .Cascade.All()
                .Inverse()
                .LazyLoad();

            HasMany(x => x.Recepti)
                .KeyColumn("ID_Prodajna_jedinica")
                .Cascade.All()
                .Inverse()
                .LazyLoad();

            HasMany(x => x.RadnoVreme)
                .KeyColumn("ID_Prodajna_jedinica")
                .Cascade.All()
                .Inverse()
                .LazyLoad();

            HasMany(x => x.RasporedRada)
                .KeyColumn("ID_Prodajna_jedinica")
                .Cascade.All()
                .Inverse()
                .LazyLoad();

            HasMany(x => x.Kontrole)
                .KeyColumn("Prodajno_mesto")
                .Cascade.All()
                .Inverse()
                .LazyLoad();
        }
    }
}





