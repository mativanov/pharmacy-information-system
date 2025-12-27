using FluentNHibernate.Mapping;
using II_deo_projekta_baze.Entiteti;

namespace II_deo_projekta_baze.Mapiranja
{
    public class PrimarnaGrupaMapiranje : ClassMap<PrimarnaGrupa>
    {
        public PrimarnaGrupaMapiranje()
        {
            Table("PRIMARNA_GRUPA");

            Id(x => x.Id, "ID").GeneratedBy.Assigned();

            Map(x => x.NazivGrupe, "NAZIV_GRUPE");

            HasMany(x => x.Lekovi)
                .KeyColumn("PRIMARNA_GRUPA_ID")
                .Cascade.All()
                .Inverse();
        }
    }
}