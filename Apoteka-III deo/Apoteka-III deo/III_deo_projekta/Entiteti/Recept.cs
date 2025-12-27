using System;
using System.Collections.Generic;

namespace III_deo_projekta.Entiteti
{
    public class Recept
    {
        public virtual string Serijski_broj { get; set; } = null!;
        public virtual string SifraLekara { get; set; } = null!;
        public virtual DateTime Datum { get; set; }
        public virtual string Status { get; set; } = null!;
        public virtual string? NazivUstanove { get; set; }
        public virtual ProdajnaJedinica ProdajnaJedinica { get; set; } = null!;
        public virtual IList<StavkaRecepta> Stavke { get; set; }

        public Recept()
        {
            Stavke = new List<StavkaRecepta>();
        }
    }
}
