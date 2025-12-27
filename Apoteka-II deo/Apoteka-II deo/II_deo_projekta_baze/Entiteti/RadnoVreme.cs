using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace II_deo_projekta_baze.Entiteti
{
    public class RadnoVreme
    {
        public virtual int Id { get; set; }
        public virtual DateTime VremeOd { get; set; }
        public virtual DateTime VremeDo { get; set; }
        public virtual string DanUNedelji { get; set; }
        public virtual ProdajnaJedinica ProdajnaJedinica { get; set; }

        public RadnoVreme()
        {
        }
    }
}