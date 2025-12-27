using System;
using System.Collections.Generic;

namespace III_deo_projekta.Entiteti
{
    public class Farmaceut
    {
        public virtual string MaticniBroj { get; set; } = null!;
        public virtual DateTime DatumDiplomiranja { get; set; }
        public virtual string BrojLicence { get; set; } = null!;
        public virtual DateTime DatumObnove { get; set; }
        public virtual string Specijalnost { get; set; } = null!;
        public virtual Zaposleni Zaposleni { get; set; } = null!;
        public virtual IList<ProdajnaJedinica> OdgovornZaProdajnaJedinica { get; set; }

        public Farmaceut()
        {
            OdgovornZaProdajnaJedinica = new List<ProdajnaJedinica>();
        }
    }
}
