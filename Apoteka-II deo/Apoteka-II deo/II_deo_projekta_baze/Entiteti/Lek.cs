using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace II_deo_projekta_baze.Entiteti
{
    public class Lek
    {
        public virtual string KomercijaliNaziv { get; set; }
        public virtual string HemijskiNaziv { get; set; }
        public virtual string Dejstvo { get; set; }
        public virtual Proizvodjac Proizvodjac { get; set; }
        public virtual PrimarnaGrupa PrimarnaGrupa { get; set; }
        public virtual IList<OblikPakovanja> ObliciPakovanja { get; set; }
        public virtual IList<SekundarnaKategorija> SekundarneKategorije { get; set; }
        public virtual IList<Distribucija> Distribucije { get; set; }
        public virtual IList<Zaliha> Zalihe { get; set; }
        public virtual IList<StavkaRecepta> StavkeRecepata { get; set; }

        public Lek()
        {
            ObliciPakovanja = new List<OblikPakovanja>();
            SekundarneKategorije = new List<SekundarnaKategorija>();
            Distribucije = new List<Distribucija>();
            Zalihe = new List<Zaliha>();
            StavkeRecepata = new List<StavkaRecepta>();
        }
    }
}