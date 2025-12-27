using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace III_deo_projekta.DTOs
{
    public record ProdajnaJedinicaSummaryDto(
        int Id,
        string Naziv,
        string Tip,
        string Mesto,
        string Ulica,
        string Broj,
        string PostanskiBroj,
        int? ApotekarskaUstanovaId,
        string OdgovorniFarmaceutMaticniBroj);

    public record ProdajnaJedinicaDetailsDto(
        int Id,
        string Naziv,
        string Tip,
        string Mesto,
        string Ulica,
        string Broj,
        string PostanskiBroj,
        int? ApotekarskaUstanovaId,
        string OdgovorniFarmaceutMaticniBroj,
        IReadOnlyCollection<RadnoVremeDto> RadnaVremena,
        IReadOnlyCollection<ZalihaSummaryDto> Zalihe,
        IReadOnlyCollection<KontrolaSummaryDto> Kontrole,
        IReadOnlyCollection<ReceptSummaryDto> Recepti);

    public record ProdajnaJedinicaUpsertDto(
        [Required] string Naziv,
        [Required] string Tip,
        [Required] string Mesto,
        [Required] string Ulica,
        [Required] string Broj,
        [Required] string PostanskiBroj,
        [Range(1, int.MaxValue)] int ApotekarskaUstanovaId,
        [Required] string OdgovorniFarmaceutMaticniBroj);
}