using System.Collections.Generic;

namespace III_deo_projekta.Entiteti
{
    public class Magacioner
    {
        public virtual string MaticniBroj { get; set; } = null!;
        public virtual Zaposleni Zaposleni { get; set; } = null!;
        public virtual IList<Zaliha> Zalihe { get; set; }

        public Magacioner()
        {
            Zalihe = new List<Zaliha>();
        }
    }
}
