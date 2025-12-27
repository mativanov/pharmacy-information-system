using FluentNHibernate.Mapping;
using III_deo_projekta.Entiteti;

namespace III_deo_projekta.Mapiranja
{
    public class DistributerMapiranje : ClassMap<Distributer>
    {
        public DistributerMapiranje()
        {
            Table("DISTRIBUTER");

            Id(x => x.Id, "DISTRIBUTER_ID").GeneratedBy.TriggerIdentity();
        }
    }
}





