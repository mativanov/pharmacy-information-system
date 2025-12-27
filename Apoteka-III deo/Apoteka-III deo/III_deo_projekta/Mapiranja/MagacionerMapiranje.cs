using FluentNHibernate.Mapping;
using III_deo_projekta.Entiteti;

namespace III_deo_projekta.Mapiranja
{
    public class MagacionerMapiranje : ClassMap<Magacioner>
    {
        public MagacionerMapiranje()
        {
            Table("Magacioner");

            Id(x => x.MaticniBroj, "Maticni_broj").GeneratedBy.Foreign("Zaposleni");

            HasOne(x => x.Zaposleni).Constrained();

            HasMany(x => x.Zalihe)
                .KeyColumn("MATICNI_BROJ_MAGACIONER")
                .Cascade.All()
                .Inverse();
        }
    }
}
