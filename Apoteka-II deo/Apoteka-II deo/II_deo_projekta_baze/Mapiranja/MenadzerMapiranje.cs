using FluentNHibernate.Mapping;
using II_deo_projekta_baze.Entiteti;

namespace II_deo_projekta_baze.Mapiranja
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