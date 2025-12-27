using FluentNHibernate.Mapping;
using II_deo_projekta_baze.Entiteti;

namespace II_deo_projekta_baze.Mapiranja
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