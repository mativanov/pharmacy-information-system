using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace II_deo_projekta_baze.Entiteti
{
    public class Menadzer
    {
        public virtual string MaticniBroj { get; set; }
        public virtual Zaposleni Zaposleni { get; set; }
        public virtual IList<Kontrola> Kontrole { get; set; }

        public Menadzer()
        {
            Kontrole = new List<Kontrola>();
        }
    }
}