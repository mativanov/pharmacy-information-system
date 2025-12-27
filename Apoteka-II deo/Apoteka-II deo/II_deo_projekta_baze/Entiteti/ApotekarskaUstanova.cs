using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace II_deo_projekta_baze.Entiteti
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