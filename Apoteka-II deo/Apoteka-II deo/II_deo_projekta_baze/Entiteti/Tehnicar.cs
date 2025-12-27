using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace II_deo_projekta_baze.Entiteti
{
    public class Tehnicar
    {
        public virtual string MaticniBroj { get; set; }
        public virtual Zaposleni Zaposleni { get; set; }

        public Tehnicar()
        {
        }
    }
}