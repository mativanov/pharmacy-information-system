namespace III_deo_projekta.Entiteti
{
    public class Tehnicar
    {
        public virtual string MaticniBroj { get; set; } = null!;
        public virtual Zaposleni Zaposleni { get; set; } = null!;
    }
}
