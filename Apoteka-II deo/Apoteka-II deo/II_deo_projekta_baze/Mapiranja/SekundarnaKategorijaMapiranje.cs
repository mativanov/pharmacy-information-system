using FluentNHibernate.Mapping;
using II_deo_projekta_baze.Entiteti;

namespace II_deo_projekta_baze.Mapiranja
{
    public class SekundarnaKategorijaMapiranje : ClassMap<SekundarnaKategorija>
    {
        public SekundarnaKategorijaMapiranje()
        {
            Table("SEKUNDARNA_KATEGORIJA");

            Id(x => x.Id, "ID").GeneratedBy.Assigned();

            Map(x => x.NazivKategorije, "NAZIV_KATEGORIJE");

            HasManyToMany(x => x.Lekovi)
                .Table("LEK_SEKUNDARNA_KATEGORIJA")
                .ParentKeyColumn("SEKUNDARNA_KATEGORIJA_ID")
                .ChildKeyColumn("KOMERCIJALNI_NAZIV_LEK")
                .Inverse();
        }
    }
}