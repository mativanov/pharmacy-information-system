using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace II_deo_projekta_baze.Entiteti
{
    public class Kontrola
    {
        public virtual int Id { get; set; }
        public virtual DateTime Datum { get; set; }
        public virtual string Napomena { get; set; }
        public virtual Menadzer Menadzer { get; set; }
        public virtual ProdajnaJedinica ProdajnaJedinica { get; set; }

        public Kontrola()
        {
        }
    }
}