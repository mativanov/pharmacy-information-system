using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace III_deo_projekta.DTOs
{
    public record LekSummaryDto(
        string KomercijalniNaziv,
        [Required] string HemijskiNaziv,
        string? Dejstvo,
        [Range(1, int.MaxValue)] int ProizvodjacId);

    public record LekDetailsDto(
        string KomercijalniNaziv,
        [Required] string HemijskiNaziv,
        string? Dejstvo,
        ProizvodjacDto? Proizvodjac,
        IReadOnlyCollection<OblikPakovanjaDto> ObliciPakovanja);

    public record LekUpsertDto(
        [Required] string KomercijalniNaziv,
        [Required] string HemijskiNaziv,
        string? Dejstvo,
        [Range(1, int.MaxValue)] int ProizvodjacId);
}