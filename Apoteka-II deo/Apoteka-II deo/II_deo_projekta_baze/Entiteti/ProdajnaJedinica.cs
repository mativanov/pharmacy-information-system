using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace II_deo_projekta_baze.Entiteti
{
    public class ProdajnaJedinica
    {
        public virtual int Id { get; set; }
        public virtual string Broj { get; set; }
        public virtual string Ulica { get; set; }
        public virtual string PostanskiBroj { get; set; }
        public virtual string Naziv { get; set; }
        public virtual string Tip { get; set; }
        public virtual string Mesto { get; set; }
        public virtual IList<RadnoVreme> RadnoVreme { get; set; }
        public virtual ApotekarskaUstanova ApotekarskaUstanova { get; set; }
        public virtual Farmaceut OdgovorniFarmaceut { get; set; }
        public virtual IList<Zaliha> Zalihe { get; set; }
        public virtual IList<Recept> Recepti { get; set; }
        public virtual IList<RasporedRada> RasporedRada { get; set; }
        public virtual IList<Kontrola> Kontrole { get; set; }

        public ProdajnaJedinica()
        {
            Zalihe = new List<Zaliha>();
            Recepti = new List<Recept>();
            RasporedRada = new List<RasporedRada>();
            Kontrole = new List<Kontrola>();
            RadnoVreme = new List<RadnoVreme>();
        }
    }
}