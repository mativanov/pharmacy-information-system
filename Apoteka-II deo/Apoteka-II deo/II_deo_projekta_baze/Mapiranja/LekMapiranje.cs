using FluentNHibernate.Mapping;
using II_deo_projekta_baze.Entiteti;

namespace II_deo_projekta_baze.Mapiranja
{
    public class LekMapiranje : ClassMap<Lek>
    {
        public LekMapiranje()
        {
            Table("LEK");

            Id(x => x.KomercijaliNaziv, "KOMERCIJALNI_NAZIV").GeneratedBy.Assigned();

            Map(x => x.HemijskiNaziv, "HEMIJSKI_NAZIV");
            Map(x => x.Dejstvo, "DEJSTVO");

            References(x => x.Proizvodjac, "FIRMA_ID");

            HasMany(x => x.Zalihe)
                .KeyColumn("KOMERCIJALNI_NAZIV_LEK")
                .Cascade.All()
                .Inverse();
        }
    }
}