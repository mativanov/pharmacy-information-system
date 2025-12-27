namespace III_deo_projekta.DTOs
{
    public record PrimarnaGrupaDto(int Id, string NazivGrupe);

    public record PrimarnaGrupaUpsertDto(string NazivGrupe);

    public record SekundarnaKategorijaDto(int Id, string NazivKategorije);

    public record SekundarnaKategorijaUpsertDto(string NazivKategorije);
}
