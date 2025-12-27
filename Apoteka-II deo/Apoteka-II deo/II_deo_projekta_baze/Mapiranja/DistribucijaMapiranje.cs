using FluentNHibernate.Mapping;
using II_deo_projekta_baze.Entiteti;

namespace II_deo_projekta_baze.Mapiranja
{
    public class DistribucijaMapiranje : ClassMap<Distribucija>
    {
        public DistribucijaMapiranje()
        {
            Table("DISTRIBUCIJA");

            Id(x => x.Id, "ID").GeneratedBy.Assigned();

            Map(x => x.DatumIsporuke, "DATUM_ISPORUKE");
            Map(x => x.Kolicina, "KOLICINA");

            References(x => x.Lek, "KOMERCIJALNI_NAZIV_LEK");
            References(x => x.Distributer, "DISTRIBUTER_ID");
        }
    }
}