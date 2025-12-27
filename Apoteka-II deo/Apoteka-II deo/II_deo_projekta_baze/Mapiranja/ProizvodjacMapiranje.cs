using FluentNHibernate.Mapping;
using II_deo_projekta_baze.Entiteti;

namespace II_deo_projekta_baze.Mapiranja
{
    public class ProizvodjacMapiranje : ClassMap<Proizvodjac>
    {
        public ProizvodjacMapiranje()
        {
            Table("Firma");

            Id(x => x.Id, "Firma_id").GeneratedBy.Increment();

            Map(x => x.Zemlja, "Zemlja");

            HasMany(x => x.Lekovi)
                .KeyColumn("Firma_id")
                .Cascade.All()
                .Inverse();
        }
    }
}