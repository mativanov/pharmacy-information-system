using System.Collections.Generic;

namespace III_deo_projekta.Entiteti
{
    public class Proizvodjac
    {
        public virtual int Id { get; set; }
        public virtual string Zemlja { get; set; } = null!;
        public virtual IList<Lek> Lekovi { get; set; }

        public Proizvodjac()
        {
            Lekovi = new List<Lek>();
        }
    }
}
