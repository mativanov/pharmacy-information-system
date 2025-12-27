using System.ComponentModel.DataAnnotations;
namespace III_deo_projekta.DTOs
{
    public record ProizvodjacDto(int Id, string Zemlja);

    public record ProizvodjacUpsertDto([Required] string Zemlja);
}

