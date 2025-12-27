using FluentNHibernate.Mapping;
using III_deo_projekta.Entiteti;

namespace III_deo_projekta.Mapiranja
{
    public class RasporedRadaMapiranje : ClassMap<RasporedRada>
    {
        public RasporedRadaMapiranje()
        {
            Table("RADI");

            CompositeId()
                .KeyReference(x => x.ProdajnaJedinica, "ID_PRODAJNA_JEDINICA")
                .KeyReference(x => x.Zaposleni, "MATICNI_BROJ_ZAPOSLENI");

            Map(x => x.Smena, "RASPORED_RADA");
        }
    }
}
