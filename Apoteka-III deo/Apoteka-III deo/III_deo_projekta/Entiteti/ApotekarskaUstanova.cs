using System.Collections.Generic;

namespace III_deo_projekta.Entiteti
{
    public class ApotekarskaUstanova
    {
        public virtual int Id { get; set; }
        public virtual IList<ProdajnaJedinica> ProdajneJedinice { get; set; }

        public ApotekarskaUstanova()
        {
            ProdajneJedinice = new List<ProdajnaJedinica>();
        }
    }
}
