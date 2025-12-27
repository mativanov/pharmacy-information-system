using FluentNHibernate.Mapping;
using III_deo_projekta.Entiteti;

namespace III_deo_projekta.Mapiranja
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
