using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace II_deo_projekta_baze.Entiteti
{
    public class Farmaceut
    {
        public virtual string MaticniBroj { get; set; }
        public virtual DateTime DatumDiplomiranja { get; set; }
        public virtual string BrojLicence { get; set; }
        public virtual DateTime DatumObnove { get; set; }
        public virtual string Specijalnost { get; set; }
        public virtual Zaposleni Zaposleni { get; set; }
        public virtual IList<ProdajnaJedinica> OdgovornZaProdajnaJedinica { get; set; }

        public Farmaceut()
        {
            OdgovornZaProdajnaJedinica = new List<ProdajnaJedinica>();
        }
    }
}