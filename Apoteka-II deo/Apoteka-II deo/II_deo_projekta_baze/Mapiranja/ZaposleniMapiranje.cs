using FluentNHibernate.Mapping;
using II_deo_projekta_baze.Entiteti;

namespace II_deo_projekta_baze.Mapiranja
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
                .KeyColumn("Maticni_broj_Farmaceut")
                .Cascade.All()
                .Inverse()
                .LazyLoad();
        }
    }
}