namespace III_deo_projekta.Entiteti
{
    public class StavkaRecepta
    {
        public virtual int Id { get; set; }
        public virtual int Kolicina { get; set; }
        public virtual string? PreporucenaDoza { get; set; }
        public virtual Recept Recept { get; set; } = null!;
        public virtual Lek Lek { get; set; } = null!;
        public virtual OblikPakovanja OblikPakovanja { get; set; } = null!;
    }
}
