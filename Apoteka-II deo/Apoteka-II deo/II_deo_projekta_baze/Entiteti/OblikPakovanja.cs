using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace II_deo_projekta_baze.Entiteti
{
    public class OblikPakovanja
    {
        public virtual int Id { get; set; }
        public virtual DateTime RokTrajanja { get; set; }
        public virtual string NacinCuvanja { get; set; }
        public virtual string Ambalaza { get; set; }
        public virtual string VelicinaPakovanja { get; set; }
        public virtual decimal KolicinaAktivneSupstance { get; set; }
        public virtual string JedinicaMere { get; set; }
        public virtual Lek Lek { get; set; }
        public virtual IList<StavkaRecepta> StavkeRecepata { get; set; }

        public OblikPakovanja()
        {
            StavkeRecepata = new List<StavkaRecepta>();
        }
    }
}