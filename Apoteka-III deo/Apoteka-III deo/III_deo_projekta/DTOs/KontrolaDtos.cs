using System;
using System.ComponentModel.DataAnnotations;

namespace III_deo_projekta.DTOs
{
    public record KontrolaSummaryDto(
        int Id,
        DateTime Datum,
        [Required] string MenadzerMaticniBroj);

    public record KontrolaDetailsDto(
        int Id,
        DateTime Datum,
        [Required] string MenadzerMaticniBroj,
        [Range(1, int.MaxValue)] int ProdajnaJedinicaId);

    public record KontrolaUpsertDto(
        DateTime Datum,
        [Required] string MenadzerMaticniBroj,
        [Range(1, int.MaxValue)] int ProdajnaJedinicaId);
}
