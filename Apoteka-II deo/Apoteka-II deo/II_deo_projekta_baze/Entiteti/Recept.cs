using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace II_deo_projekta_baze.Entiteti
{
    public class Recept
    {
        public virtual string Serijski_broj { get; set; }
        public virtual string SifraLekara { get; set; }
        public virtual DateTime Datum { get; set; }
        public virtual string Status { get; set; }
        public virtual string NazivUstanove { get; set; }
        public virtual ProdajnaJedinica ProdajnaJedinica { get; set; }
        public virtual IList<StavkaRecepta> Stavke { get; set; }

        public Recept()
        {
            Stavke = new List<StavkaRecepta>();
        }
    }
}