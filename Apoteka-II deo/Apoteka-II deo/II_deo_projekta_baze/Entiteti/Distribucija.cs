using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace II_deo_projekta_baze.Entiteti
{
    public class Distribucija
    {
        public virtual int Id { get; set; }
        public virtual DateTime DatumIsporuke { get; set; }
        public virtual int Kolicina { get; set; }
        public virtual Lek Lek { get; set; }
        public virtual Distributer Distributer { get; set; }

        public Distribucija()
        {
        }
    }
}