using System.ComponentModel.DataAnnotations;
using System;
using System.Collections.Generic;

namespace III_deo_projekta.DTOs
{
    public record ReceptSummaryDto(
        string SerijskiBroj,
        DateTime Datum,[Required] string Status);

    public record ReceptDetailsDto(
        string SerijskiBroj,[Required] string SifraLekara, DateTime Datum,[Required] string Status, string? NazivUstanove,[Range(1, int.MaxValue)] int ProdajnaJedinicaId,
        IReadOnlyCollection<StavkaReceptaDto> Stavke);

    public record ReceptUpsertDto([Required] string SerijskiBroj,[Required] string SifraLekara, DateTime Datum,[Required] string Status, string? NazivUstanove,[Range(1, int.MaxValue)] int ProdajnaJedinicaId,[MinLength(1)] IReadOnlyCollection<StavkaReceptaUpsertDto> Stavke);

    public record StavkaReceptaDto(
        int Id,
        int Kolicina, string? PreporucenaDoza,[Required] string LekKomercijalniNaziv,[Range(1, int.MaxValue)] int OblikPakovanjaId);

    public record StavkaReceptaUpsertDto([Range(1, int.MaxValue)] int Kolicina, string? PreporucenaDoza,[Required] string LekKomercijalniNaziv,[Range(1, int.MaxValue)] int OblikPakovanjaId);
}

