using FluentNHibernate.Mapping;
using II_deo_projekta_baze.Entiteti;

namespace II_deo_projekta_baze.Mapiranja
{
    public class ApotekarskaUstanovaMapiranje : ClassMap<ApotekarskaUstanova>
    {
        public ApotekarskaUstanovaMapiranje()
        {
            Table("Apotekarska_ustanova");

            Id(x => x.Id, "ID").GeneratedBy.Increment();

            HasMany(x => x.ProdajneJedinice)
                .KeyColumn("ID_Apotekarska_ustanova")
                .Cascade.All()
                .Inverse();
        }
    }
}