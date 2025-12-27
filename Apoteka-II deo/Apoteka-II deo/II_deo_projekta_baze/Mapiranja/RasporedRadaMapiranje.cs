using FluentNHibernate.Mapping;
using II_deo_projekta_baze.Entiteti;

namespace II_deo_projekta_baze.Mapiranja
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