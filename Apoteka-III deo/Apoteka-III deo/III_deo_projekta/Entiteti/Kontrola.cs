using System;

namespace III_deo_projekta.Entiteti
{
    public class Kontrola
    {
        public virtual int Id { get; set; }
        public virtual DateTime Datum { get; set; }
        public virtual Menadzer Menadzer { get; set; } = null!;
        public virtual ProdajnaJedinica ProdajnaJedinica { get; set; } = null!;
    }
}
