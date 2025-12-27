using System.Collections.Generic;

namespace III_deo_projekta.Entiteti
{
    public class Lek
    {
        public virtual string KomercijalniNaziv { get; set; } = null!;
        public virtual string HemijskiNaziv { get; set; } = null!;
        public virtual string? Dejstvo { get; set; }
        public virtual Proizvodjac? Proizvodjac { get; set; }
        public virtual IList<OblikPakovanja> ObliciPakovanja { get; set; }
        public virtual IList<Zaliha> Zalihe { get; set; }
        public virtual IList<StavkaRecepta> StavkeRecepata { get; set; }

        public Lek()
        {
            ObliciPakovanja = new List<OblikPakovanja>();
            Zalihe = new List<Zaliha>();
            StavkeRecepata = new List<StavkaRecepta>();
        }
    }
}
