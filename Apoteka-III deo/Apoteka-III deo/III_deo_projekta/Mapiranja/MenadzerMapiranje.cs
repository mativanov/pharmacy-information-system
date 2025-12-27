using FluentNHibernate.Mapping;
using III_deo_projekta.Entiteti;

namespace III_deo_projekta.Mapiranja
{
    public class MenadzerMapiranje : ClassMap<Menadzer>
    {
        public MenadzerMapiranje()
        {
            Table("Menadzer");

            Id(x => x.MaticniBroj, "Maticni_broj").GeneratedBy.Foreign("Zaposleni");

            HasOne(x => x.Zaposleni).Constrained();

            HasMany(x => x.Kontrole)
                .KeyColumn("MATICNI_BROJ")
                .Cascade.All()
                .Inverse();
        }
    }
}
