using FluentNHibernate.Mapping;
using III_deo_projekta.Entiteti;

namespace III_deo_projekta.Mapiranja
{
    public class PrimarnaGrupaMapiranje : ClassMap<PrimarnaGrupa>
    {
        public PrimarnaGrupaMapiranje()
        {
            Table("PRIMARNA_GRUPA");

            Id(x => x.Id, "ID").GeneratedBy.TriggerIdentity();

            Map(x => x.NazivGrupe, "NAZIV_GRUPE");
            Map(x => x.KomercijalniNazivLek, "KOMERCIJALNI_NAZIV_LEK");
        }
    }
}




