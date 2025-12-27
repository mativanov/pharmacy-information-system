using System;
using System.Collections.Generic;

namespace III_deo_projekta.Entiteti
{
    public class OblikPakovanja
    {
        public virtual int Id { get; set; }
        public virtual DateTime RokTrajanja { get; set; }
        public virtual string NacinCuvanja { get; set; } = null!;
        public virtual string Ambalaza { get; set; } = null!;
        public virtual string VelicinaPakovanja { get; set; } = null!;
        public virtual decimal KolicinaAktivneSupstance { get; set; }
        public virtual string JedinicaMere { get; set; } = null!;
        public virtual Lek Lek { get; set; } = null!;
        public virtual IList<StavkaRecepta> StavkeRecepata { get; set; }

        public OblikPakovanja()
        {
            StavkeRecepata = new List<StavkaRecepta>();
        }
    }
}
