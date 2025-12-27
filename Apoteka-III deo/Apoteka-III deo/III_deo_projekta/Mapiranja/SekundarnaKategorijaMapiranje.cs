using FluentNHibernate.Mapping;
using III_deo_projekta.Entiteti;

namespace III_deo_projekta.Mapiranja
{
    public class SekundarnaKategorijaMapiranje : ClassMap<SekundarnaKategorija>
    {
        public SekundarnaKategorijaMapiranje()
        {
            Table("SEKUNDARNA_KATEGORIJA");

            Id(x => x.Id, "ID").GeneratedBy.Identity();

            Map(x => x.NazivKategorije, "NAZIV_KATEGORIJE");
        }
    }
}




