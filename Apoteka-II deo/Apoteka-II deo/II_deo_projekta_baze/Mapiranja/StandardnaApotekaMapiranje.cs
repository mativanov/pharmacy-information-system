using FluentNHibernate.Mapping;
using II_deo_projekta_baze.Entiteti;

namespace II_deo_projekta_baze.Mapiranja
{
    public class StandardnaApotekaMapiranje : ClassMap<StandardnaApoteka>
    {
        public StandardnaApotekaMapiranje()
        {
            Table("STANDARDNA_APOTEKA");

            Id(x => x.Id, "ID_PRODAJNA_JEDINICA").GeneratedBy.Foreign("ProdajnaJedinica");

            HasOne(x => x.ProdajnaJedinica).Constrained();
        }
    }
}