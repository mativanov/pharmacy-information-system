using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace II_deo_projekta_baze.Entiteti
{
    public class RasporedRada
    {
        public virtual string Smena { get; set; }
        public virtual Zaposleni Zaposleni { get; set; }
        public virtual ProdajnaJedinica ProdajnaJedinica { get; set; }

        public RasporedRada()
        {
        }

        public override bool Equals(object obj)
        {
            if (obj == null || GetType() != obj.GetType())
                return false;

            var other = (RasporedRada)obj;
            return Zaposleni?.MaticniBroj == other.Zaposleni?.MaticniBroj &&
                   ProdajnaJedinica?.Id == other.ProdajnaJedinica?.Id;
        }

        public override int GetHashCode()
        {
            unchecked
            {
                int hash = 17;
                hash = hash * 23 + (Zaposleni?.MaticniBroj?.GetHashCode() ?? 0);
                hash = hash * 23 + (ProdajnaJedinica?.Id.GetHashCode() ?? 0);
                return hash;
            }
        }
    }
}