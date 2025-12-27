using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace II_deo_projekta_baze.Entiteti
{
    public class Zaposleni
    {
        public virtual string MaticniBroj { get; set; }
        public virtual string Ime { get; set; }
        public virtual string Prezime { get; set; }
        public virtual DateTime DatumRodjenja { get; set; }
        public virtual string Telefon { get; set; }
        public virtual string Adresa { get; set; }
        public virtual DateTime DatumZaposlenja { get; set; }
        public virtual string TipPosla { get; set; }
        public virtual IList<RasporedRada> RasporedRada { get; set; }

        public Zaposleni()
        {
            RasporedRada = new List<RasporedRada>();
        }
    }
}