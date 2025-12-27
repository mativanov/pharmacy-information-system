using FluentNHibernate.Mapping;
using II_deo_projekta_baze.Entiteti;

namespace II_deo_projekta_baze.Mapiranja
{
    public class RadnoVremeMapiranje : ClassMap<RadnoVreme>
    {
        public RadnoVremeMapiranje()
        {
            Table("Radno_vreme");

            Id(x => x.Id, "Radno_vreme_id").GeneratedBy.Increment();

            Map(x => x.VremeOd, "Vreme_Od");
            Map(x => x.VremeDo, "Vreme_Do");
            Map(x => x.DanUNedelji, "Dan_U_Nedelji");

            References(x => x.ProdajnaJedinica, "ID_Prodajna_jedinica");
        }
    }
}