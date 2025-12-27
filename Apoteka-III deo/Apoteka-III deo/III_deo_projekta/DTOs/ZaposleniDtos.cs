using System.ComponentModel.DataAnnotations;
using System;
using System.Collections.Generic;

namespace III_deo_projekta.DTOs
{
    public record ZaposleniSummaryDto(
        string MaticniBroj,[Required] string Ime,[Required] string Prezime, DateTime DatumRodjenja,
        DateTime DatumZaposlenja,[Required] string TipPosla);

    public record ZaposleniDetailsDto(
        string MaticniBroj,[Required] string Ime,[Required] string Prezime, DateTime DatumRodjenja, string? Telefon, string? Adresa, DateTime DatumZaposlenja,[Required] string TipPosla,
        bool JeTehnicar,
        bool JeMenadzer,
        bool JeMagacioner,
        FarmaceutInfoDto? Farmaceut,
        IReadOnlyCollection<RasporedRadaDto> Rasporedi);

    public record ZaposleniUpsertDto([Required] string MaticniBroj,[Required] string Ime,[Required] string Prezime, DateTime DatumRodjenja, string? Telefon, string? Adresa, DateTime DatumZaposlenja,[Required] string TipPosla, FarmaceutUpsertDto? Farmaceut);

    public record FarmaceutInfoDto(
        DateTime DatumDiplomiranja,[Required] string BrojLicence, DateTime DatumObnoveLicence,[Required] string Specijalnost);

    public record FarmaceutUpsertDto(DateTime DatumDiplomiranja,[Required] string BrojLicence, DateTime DatumObnoveLicence,[Required] string Specijalnost);
}

