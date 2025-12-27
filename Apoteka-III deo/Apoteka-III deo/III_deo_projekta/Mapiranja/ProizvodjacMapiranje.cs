using FluentNHibernate.Mapping;
using III_deo_projekta.Entiteti;

namespace III_deo_projekta.Mapiranja
{
    public class ProizvodjacMapiranje : ClassMap<Proizvodjac>
    {
        public ProizvodjacMapiranje()
        {
            Table("Firma");

            Id(x => x.Id, "FIRMA_ID").GeneratedBy.TriggerIdentity();

            Map(x => x.Zemlja, "ZEMLJA");

            HasMany(x => x.Lekovi)
                .KeyColumn("FIRMA_ID")
                .Cascade.All()
                .Inverse();
        }
    }
}





