using FluentNHibernate.Mapping;
using II_deo_projekta_baze.Entiteti;

namespace II_deo_projekta_baze.Mapiranja
{
    public class KontrolaMapiranje : ClassMap<Kontrola>
    {
        public KontrolaMapiranje()
        {
            Table("KONTROLA");

            Id(x => x.Id, "ID").GeneratedBy.Assigned();

            Map(x => x.Datum, "DATUM");
            // Schema currently has no NAPOMENA column; keep property read-only null.
            Map(x => x.Napomena).Formula("NULL");

            References(x => x.Menadzer, "MATICNI_BROJ");
            References(x => x.ProdajnaJedinica, "PRODAJNO_MESTO");
        }
    }
}
