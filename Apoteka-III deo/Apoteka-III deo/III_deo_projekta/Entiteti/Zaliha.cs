using System;

namespace III_deo_projekta.Entiteti
{
    public class Zaliha
    {
        public virtual int Id { get; set; }
        public virtual DateTime DatumPoslednjeIsporuke { get; set; }
        public virtual int KolicinaNaStanju { get; set; }
        public virtual ProdajnaJedinica ProdajnaJedinica { get; set; } = null!;
        public virtual Lek Lek { get; set; } = null!;
        public virtual Magacioner? OdgovornaOsoba { get; set; }
    }
}
