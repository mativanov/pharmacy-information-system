using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace II_deo_projekta_baze.Entiteti
{
    public class Proizvodjac
    {
        public virtual int Id { get; set; }
        public virtual string Zemlja { get; set; }
        public virtual IList<Lek> Lekovi { get; set; }

        public Proizvodjac()
        {
            Lekovi = new List<Lek>();
        }
    }
}