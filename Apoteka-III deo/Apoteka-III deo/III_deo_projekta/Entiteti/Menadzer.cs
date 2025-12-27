using System.Collections.Generic;

namespace III_deo_projekta.Entiteti
{
    public class Menadzer
    {
        public virtual string MaticniBroj { get; set; } = null!;
        public virtual Zaposleni Zaposleni { get; set; } = null!;
        public virtual IList<Kontrola> Kontrole { get; set; }

        public Menadzer()
        {
            Kontrole = new List<Kontrola>();
        }
    }
}
