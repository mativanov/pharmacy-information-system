using FluentNHibernate.Mapping;
using II_deo_projekta_baze.Entiteti;

namespace II_deo_projekta_baze.Mapiranja
{
    public class ZalihaMapiranje : ClassMap<Zaliha>
    {
        public ZalihaMapiranje()
        {
            Table("ZALIHA");

            Id(x => x.Id, "ID").GeneratedBy.Assigned();

            Map(x => x.DatumPoslednjeIsporuke, "DATUM_POSLEDNJE_ISPORUKE");
            Map(x => x.KolicinaNaStanju, "KOLICINA_NA_STANJU");

            References(x => x.ProdajnaJedinica, "ID_PRODAJNA_JEDINICA");
            References(x => x.Lek, "KOMERCIJALNI_NAZIV_LEK");
        }
    }
}