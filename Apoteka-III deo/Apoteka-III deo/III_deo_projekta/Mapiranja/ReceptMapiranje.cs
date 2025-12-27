using FluentNHibernate.Mapping;
using III_deo_projekta.Entiteti;

namespace III_deo_projekta.Mapiranja
{
    public class ReceptMapiranje : ClassMap<Recept>
    {
        public ReceptMapiranje()
        {
            Table("Recept");

            Id(x => x.Serijski_broj, "Serijski_broj").GeneratedBy.Assigned();

            Map(x => x.SifraLekara, "Sifra_lekara");
            Map(x => x.Datum, "Datum");
            Map(x => x.Status, "Status");
            Map(x => x.NazivUstanove, "Naziv_Ustanove").Nullable();

            References(x => x.ProdajnaJedinica, "ID_Prodajna_jedinica");

            HasMany(x => x.Stavke)
                .KeyColumn("Serijski_broj")
                .Cascade.AllDeleteOrphan()
                .Inverse()
                .LazyLoad();
        }
    }
}
