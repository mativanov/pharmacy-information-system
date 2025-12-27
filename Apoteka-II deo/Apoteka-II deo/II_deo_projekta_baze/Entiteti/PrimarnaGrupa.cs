using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace II_deo_projekta_baze.Entiteti
{
    public class PrimarnaGrupa
    {
        public virtual int Id { get; set; }
        public virtual string NazivGrupe { get; set; }
        public virtual IList<Lek> Lekovi { get; set; }

        public PrimarnaGrupa()
        {
            Lekovi = new List<Lek>();
        }
    }
}