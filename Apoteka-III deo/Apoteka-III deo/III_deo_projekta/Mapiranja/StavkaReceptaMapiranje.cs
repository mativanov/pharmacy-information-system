using FluentNHibernate.Mapping;
using III_deo_projekta.Entiteti;

namespace III_deo_projekta.Mapiranja
{
    public class StavkaReceptaMapiranje : ClassMap<StavkaRecepta>
    {
        public StavkaReceptaMapiranje()
        {
            Table("Stavke_Recepta");

            Id(x => x.Id, "ID").GeneratedBy.TriggerIdentity();

            Map(x => x.Kolicina, "Kolicina");
            Map(x => x.PreporucenaDoza, "Preporucena_Doza").Nullable();

            References(x => x.Recept, "Serijski_broj");
            References(x => x.Lek, "Komercijalni_naziv_Lek").Nullable();
            References(x => x.OblikPakovanja, "ID_Oblik_Pakovanja").Nullable();
        }
    }
}





