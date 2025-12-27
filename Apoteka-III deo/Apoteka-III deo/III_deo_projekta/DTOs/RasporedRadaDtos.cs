using System.ComponentModel.DataAnnotations;
namespace III_deo_projekta.DTOs
{
    public record RasporedRadaDto(string Smena, int ProdajnaJedinicaId);

    public record RasporedRadaUpsertDto([Required] string Smena, [Range(1, int.MaxValue)] int ProdajnaJedinicaId);
}

