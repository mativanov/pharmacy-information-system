using FluentNHibernate.Mapping;
using III_deo_projekta.Entiteti;

namespace III_deo_projekta.Mapiranja
{
    public class ZaposleniMapiranje : ClassMap<Zaposleni>
    {
        public ZaposleniMapiranje()
        {
            Table("Zaposleni");

            Id(x => x.MaticniBroj, "Maticni_broj").GeneratedBy.Assigned();

            Map(x => x.Ime, "Ime");
            Map(x => x.Prezime, "Prezime");
            Map(x => x.DatumRodjenja, "Datum_Rodjenja");
            Map(x => x.Telefon, "Telefon");
            Map(x => x.Adresa, "Adresa");
            Map(x => x.DatumZaposlenja, "Datum_Zaposlenja");
            Map(x => x.TipPosla, "Tip_Posla");

            HasMany(x => x.RasporedRada)
                .KeyColumn("MATICNI_BROJ_ZAPOSLENI")
                .Cascade.All()
                .Inverse()
                .LazyLoad();
        }
    }
}
