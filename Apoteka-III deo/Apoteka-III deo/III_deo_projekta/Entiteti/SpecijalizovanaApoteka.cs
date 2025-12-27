namespace III_deo_projekta.Entiteti
{
    public class SpecijalizovanaApoteka
    {
        public virtual int Id { get; set; }
        public virtual ProdajnaJedinica ProdajnaJedinica { get; set; } = null!;
    }
}
