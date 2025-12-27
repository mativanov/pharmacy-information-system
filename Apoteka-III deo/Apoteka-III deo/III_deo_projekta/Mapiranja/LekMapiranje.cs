using FluentNHibernate.Mapping;
using III_deo_projekta.Entiteti;

namespace III_deo_projekta.Mapiranja
{
    public class LekMapiranje : ClassMap<Lek>
    {
        public LekMapiranje()
        {
            Table("LEK");

            Id(x => x.KomercijalniNaziv, "KOMERCIJALNI_NAZIV").GeneratedBy.Assigned();

            Map(x => x.HemijskiNaziv, "HEMIJSKI_NAZIV");
            Map(x => x.Dejstvo, "DEJSTVO");

            References(x => x.Proizvodjac, "FIRMA_ID");

            HasMany(x => x.ObliciPakovanja)
                .KeyColumn("KOMERCIJALNI_NAZIV_LEK")
                .Cascade.All()
                .Inverse();

            HasMany(x => x.Zalihe)
                .KeyColumn("KOMERCIJALNI_NAZIV_LEK")
                .Cascade.All()
                .Inverse();

            HasMany(x => x.StavkeRecepata)
                .KeyColumn("KOMERCIJALNI_NAZIV_LEK")
                .Cascade.All()
                .Inverse();
        }
    }
}
