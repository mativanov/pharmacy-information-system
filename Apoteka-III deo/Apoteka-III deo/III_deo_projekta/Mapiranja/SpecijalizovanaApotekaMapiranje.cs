using FluentNHibernate.Mapping;
using III_deo_projekta.Entiteti;

namespace III_deo_projekta.Mapiranja
{
    public class SpecijalizovanaApotekaMapiranje : ClassMap<SpecijalizovanaApoteka>
    {
        public SpecijalizovanaApotekaMapiranje()
        {
            Table("SPECIJALIZOVANA");

            Id(x => x.Id, "ID_PRODAJNA_JEDINICA").GeneratedBy.Foreign("ProdajnaJedinica");

            HasOne(x => x.ProdajnaJedinica).Constrained();
        }
    }
}
