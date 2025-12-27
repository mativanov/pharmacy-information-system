using FluentNHibernate.Mapping;
using II_deo_projekta_baze.Entiteti;

namespace II_deo_projekta_baze.Mapiranja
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