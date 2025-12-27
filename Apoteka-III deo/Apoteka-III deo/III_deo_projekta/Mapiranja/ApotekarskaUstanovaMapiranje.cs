using FluentNHibernate.Mapping;
using III_deo_projekta.Entiteti;

namespace III_deo_projekta.Mapiranja
{
    public class ApotekarskaUstanovaMapiranje : ClassMap<ApotekarskaUstanova>
    {
        public ApotekarskaUstanovaMapiranje()
        {
            Table("Apotekarska_ustanova");

            Id(x => x.Id, "ID").GeneratedBy.TriggerIdentity();

            HasMany(x => x.ProdajneJedinice)
                .KeyColumn("ID_Apotekarska_ustanova")
                .Cascade.All()
                .Inverse();
        }
    }
}





