using FluentNHibernate.Mapping;
using III_deo_projekta.Entiteti;

namespace III_deo_projekta.Mapiranja
{
    public class RadnoVremeMapiranje : ClassMap<RadnoVreme>
    {
        public RadnoVremeMapiranje()
        {
            Table("Radno_vreme");

            Id(x => x.Id, "Radno_vreme_id").GeneratedBy.TriggerIdentity();

            Map(x => x.VremeOd, "Vreme_Od");
            Map(x => x.VremeDo, "Vreme_Do");
            Map(x => x.DanUNedelji, "Dan_U_Nedelji");

            References(x => x.ProdajnaJedinica, "ID_Prodajna_jedinica");
        }
    }
}





