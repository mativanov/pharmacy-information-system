using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace II_deo_projekta_baze.Entiteti
{
    public class Distributer
    {
        public virtual int Id { get; set; }
        public virtual string Naziv { get; set; }
        public virtual string Adresa { get; set; }
        public virtual string Kontakt { get; set; }
        public virtual IList<Distribucija> Distribucije { get; set; }

        public Distributer()
        {
            Distribucije = new List<Distribucija>();
        }
    }
}