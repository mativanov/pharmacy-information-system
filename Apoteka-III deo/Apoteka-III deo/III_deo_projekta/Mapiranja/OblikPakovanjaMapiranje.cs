using FluentNHibernate.Mapping;
using III_deo_projekta.Entiteti;

namespace III_deo_projekta.Mapiranja
{
    public class OblikPakovanjaMapiranje : ClassMap<OblikPakovanja>
    {
        public OblikPakovanjaMapiranje()
        {
            Table("OBLIK_PAKOVANJA");

            Id(x => x.Id, "ID").GeneratedBy.TriggerIdentity();

            Map(x => x.RokTrajanja, "ROK_TRAJANJA");
            Map(x => x.NacinCuvanja, "NACIN_CUVANJA");
            Map(x => x.Ambalaza, "AMBALAZA");
            Map(x => x.VelicinaPakovanja, "VELICINA_PAKOVANJA");
            Map(x => x.KolicinaAktivneSupstance, "KOLICINA_AKTIVNE_SUPSTANCE");
            Map(x => x.JedinicaMere, "JEDINICA_MERE");

            References(x => x.Lek, "KOMERCIJALNI_NAZIV_LEK");

            HasMany(x => x.StavkeRecepata)
                .KeyColumn("ID_OBLIK_PAKOVANJA")
                .Cascade.All()
                .Inverse();
        }
    }
}




