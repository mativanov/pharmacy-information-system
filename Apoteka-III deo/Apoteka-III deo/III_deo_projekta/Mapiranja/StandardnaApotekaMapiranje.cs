using FluentNHibernate.Mapping;
using III_deo_projekta.Entiteti;

namespace III_deo_projekta.Mapiranja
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
