using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace II_deo_projekta_baze.Entiteti
{
    public class ApotekaSaLaboratorijom
    {
        public virtual int Id { get; set; }
        public virtual ProdajnaJedinica ProdajnaJedinica { get; set; }

        public ApotekaSaLaboratorijom()
        {
        }
    }
}