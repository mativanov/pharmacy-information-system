using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace II_deo_projekta_baze.Entiteti
{
    public class Magacioner
    {
        public virtual string MaticniBroj { get; set; }
        public virtual Zaposleni Zaposleni { get; set; }
        public virtual IList<Zaliha> Zalihe { get; set; }

        public Magacioner()
        {
            Zalihe = new List<Zaliha>();
        }
    }
}