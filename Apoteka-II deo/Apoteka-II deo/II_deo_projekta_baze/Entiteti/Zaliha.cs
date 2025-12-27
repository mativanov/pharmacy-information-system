using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace II_deo_projekta_baze.Entiteti
{
    public class Zaliha
    {
        public virtual int Id { get; set; }
        public virtual DateTime DatumPoslednjeIsporuke { get; set; }
        public virtual int KolicinaNaStanju { get; set; }
        public virtual ProdajnaJedinica ProdajnaJedinica { get; set; }
        public virtual Lek Lek { get; set; }
        public virtual Magacioner OdgovornaOsoba { get; set; }

        public Zaliha()
        {
        }
    }
}