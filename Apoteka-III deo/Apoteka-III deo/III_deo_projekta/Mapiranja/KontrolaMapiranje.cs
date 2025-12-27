using FluentNHibernate.Mapping;
using III_deo_projekta.Entiteti;

namespace III_deo_projekta.Mapiranja
{
    public class KontrolaMapiranje : ClassMap<Kontrola>
    {
        public KontrolaMapiranje()
        {
            Table("KONTROLA");

            Id(x => x.Id, "ID").GeneratedBy.TriggerIdentity();

            Map(x => x.Datum, "DATUM");

            References(x => x.Menadzer, "MATICNI_BROJ");
            References(x => x.ProdajnaJedinica, "PRODAJNO_MESTO");
        }
    }
}




