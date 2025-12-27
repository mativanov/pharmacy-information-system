using FluentNHibernate.Mapping;
using II_deo_projekta_baze.Entiteti;

namespace II_deo_projekta_baze.Mapiranja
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