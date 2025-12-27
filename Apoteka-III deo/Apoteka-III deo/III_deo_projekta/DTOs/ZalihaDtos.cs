using System.ComponentModel.DataAnnotations;
using System;

namespace III_deo_projekta.DTOs
{
    public record ZalihaSummaryDto(
        int Id,
        string LekKomercijalniNaziv,
        [Range(0, int.MaxValue)] int KolicinaNaStanju,
        DateTime DatumPoslednjeIsporuke,
        [Required] string MagacionerMaticniBroj);

    public record ZalihaDetailsDto(
        int Id,
        string LekKomercijalniNaziv,
        [Range(0, int.MaxValue)] int KolicinaNaStanju,
        DateTime DatumPoslednjeIsporuke,
        [Required] string MagacionerMaticniBroj,
        [Range(1, int.MaxValue)] int ProdajnaJedinicaId);

    public record ZalihaUpsertDto(
        [Required] string LekKomercijalniNaziv,
        [Range(0, int.MaxValue)] int KolicinaNaStanju,
        DateTime DatumPoslednjeIsporuke,
        [Required] string MagacionerMaticniBroj,
        [Range(1, int.MaxValue)] int ProdajnaJedinicaId);
}