using System.Collections.Generic;

namespace III_deo_projekta.Entiteti
{
    public class ProdajnaJedinica
    {
        public virtual int Id { get; set; }
        public virtual string Broj { get; set; } = null!;
        public virtual string Ulica { get; set; } = null!;
        public virtual string PostanskiBroj { get; set; } = null!;
        public virtual string Naziv { get; set; } = null!;
        public virtual string Tip { get; set; } = null!;
        public virtual string Mesto { get; set; } = null!;
        public virtual IList<RadnoVreme> RadnoVreme { get; set; }
        public virtual ApotekarskaUstanova ApotekarskaUstanova { get; set; } = null!;
        public virtual Farmaceut? OdgovorniFarmaceut { get; set; }
        public virtual IList<Zaliha> Zalihe { get; set; }
        public virtual IList<Recept> Recepti { get; set; }
        public virtual IList<RasporedRada> RasporedRada { get; set; }
        public virtual IList<Kontrola> Kontrole { get; set; }

        public ProdajnaJedinica()
        {
            RadnoVreme = new List<RadnoVreme>();
            Zalihe = new List<Zaliha>();
            Recepti = new List<Recept>();
            RasporedRada = new List<RasporedRada>();
            Kontrole = new List<Kontrola>();
        }
    }
}
