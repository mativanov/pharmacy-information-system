using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace II_deo_projekta_baze.Entiteti
{
    public class StandardnaApoteka
    {
        public virtual int Id { get; set; }
        public virtual ProdajnaJedinica ProdajnaJedinica { get; set; }

        public StandardnaApoteka()
        {
        }
    }
}