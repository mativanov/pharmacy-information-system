using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace II_deo_projekta_baze.Entiteti
{
    public class StavkaRecepta
    {
        public virtual int Id { get; set; }
        public virtual int Kolicina { get; set; }
        public virtual string PreporucenaDoza { get; set; }
        public virtual Recept Recept { get; set; }
        public virtual Lek Lek { get; set; }
        public virtual OblikPakovanja OblikPakovanja { get; set; }

        public StavkaRecepta()
        {
        }
    }
}