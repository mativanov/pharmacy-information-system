using FluentNHibernate.Mapping;
using III_deo_projekta.Entiteti;

namespace III_deo_projekta.Mapiranja
{
    public class TehnicarMapiranje : ClassMap<Tehnicar>
    {
        public TehnicarMapiranje()
        {
            Table("Tehnicar");

            Id(x => x.MaticniBroj, "Maticni_broj").GeneratedBy.Foreign("Zaposleni");

            HasOne(x => x.Zaposleni).Constrained();
        }
    }
}
