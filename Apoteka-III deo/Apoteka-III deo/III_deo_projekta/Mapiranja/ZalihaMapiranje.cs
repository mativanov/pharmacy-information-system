using FluentNHibernate.Mapping;
using III_deo_projekta.Entiteti;

namespace III_deo_projekta.Mapiranja
{
    public class ZalihaMapiranje : ClassMap<Zaliha>
    {
        public ZalihaMapiranje()
        {
            Table("ZALIHA");

            Id(x => x.Id, "ID").GeneratedBy.TriggerIdentity();

            Map(x => x.DatumPoslednjeIsporuke, "DATUM_POSLEDNJE_ISPORUKE");
            Map(x => x.KolicinaNaStanju, "KOLICINA_NA_STANJU");

            References(x => x.ProdajnaJedinica, "ID_PRODAJNA_JEDINICA");
            References(x => x.Lek, "KOMERCIJALNI_NAZIV_LEK");
            References(x => x.OdgovornaOsoba, "MATICNI_BROJ_MAGACIONER").Nullable();
        }
    }
}




