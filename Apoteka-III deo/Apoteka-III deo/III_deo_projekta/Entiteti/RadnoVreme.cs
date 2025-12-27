using System;

namespace III_deo_projekta.Entiteti
{
    public class RadnoVreme
    {
        public virtual int Id { get; set; }
        public virtual DateTime VremeOd { get; set; }
        public virtual DateTime VremeDo { get; set; }
        public virtual string DanUNedelji { get; set; } = null!;
        public virtual ProdajnaJedinica ProdajnaJedinica { get; set; } = null!;
    }
}
