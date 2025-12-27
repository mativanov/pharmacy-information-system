using System;
using System.Collections.Generic;

namespace III_deo_projekta.Entiteti
{
    public class Zaposleni
    {
        public virtual string MaticniBroj { get; set; } = null!;
        public virtual string Ime { get; set; } = null!;
        public virtual string Prezime { get; set; } = null!;
        public virtual DateTime DatumRodjenja { get; set; }
        public virtual string? Telefon { get; set; }
        public virtual string? Adresa { get; set; }
        public virtual DateTime DatumZaposlenja { get; set; }
        public virtual string TipPosla { get; set; } = null!;
        public virtual IList<RasporedRada> RasporedRada { get; set; }

        public Zaposleni()
        {
            RasporedRada = new List<RasporedRada>();
        }
    }
}
