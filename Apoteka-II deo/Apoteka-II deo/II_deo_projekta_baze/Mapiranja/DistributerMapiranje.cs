using FluentNHibernate.Mapping;
using II_deo_projekta_baze.Entiteti;

namespace II_deo_projekta_baze.Mapiranja
{
    public class DistributerMapiranje : ClassMap<Distributer>
    {
        public DistributerMapiranje()
        {
            Table("DISTRIBUTER");

            Id(x => x.Id, "DISTRIBUTER_ID").GeneratedBy.Assigned();

            Map(x => x.Naziv, "NAZIV");
            Map(x => x.Adresa, "ADRESA");
            Map(x => x.Kontakt, "KONTAKT");

            HasMany(x => x.Distribucije)
                .KeyColumn("DISTRIBUTER_ID")
                .Cascade.All()
                .Inverse();
        }
    }
}