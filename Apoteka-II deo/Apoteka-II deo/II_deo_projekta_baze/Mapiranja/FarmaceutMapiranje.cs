using FluentNHibernate.Mapping;
using II_deo_projekta_baze.Entiteti;

namespace II_deo_projekta_baze.Mapiranja
{
    public class FarmaceutMapiranje : ClassMap<Farmaceut>
    {
        public FarmaceutMapiranje()
        {
            Table("Farmaceut");

            Id(x => x.MaticniBroj, "Maticni_broj").GeneratedBy.Foreign("Zaposleni");

            Map(x => x.DatumDiplomiranja, "Datum_Diplomiranja");
            Map(x => x.BrojLicence, "Broj_Licence");
            Map(x => x.DatumObnove, "Datum_Obnove_Licence");
            Map(x => x.Specijalnost, "Specijalnost");

            HasOne(x => x.Zaposleni).Constrained();

        }
    }
}