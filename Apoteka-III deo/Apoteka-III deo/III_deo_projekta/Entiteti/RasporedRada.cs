namespace III_deo_projekta.Entiteti
{
    public class RasporedRada
    {
        public virtual string Smena { get; set; } = null!;
        public virtual Zaposleni Zaposleni { get; set; } = null!;
        public virtual ProdajnaJedinica ProdajnaJedinica { get; set; } = null!;

        public override bool Equals(object? obj)
        {
            if (obj == null || GetType() != obj.GetType())
            {
                return false;
            }

            var other = (RasporedRada)obj;
            return Zaposleni?.MaticniBroj == other.Zaposleni?.MaticniBroj &&
                   ProdajnaJedinica?.Id == other.ProdajnaJedinica?.Id;
        }

        public override int GetHashCode()
        {
            unchecked
            {
                var hash = 17;
                hash = hash * 23 + (Zaposleni?.MaticniBroj?.GetHashCode() ?? 0);
                hash = hash * 23 + (ProdajnaJedinica?.Id.GetHashCode() ?? 0);
                return hash;
            }
        }
    }
}
