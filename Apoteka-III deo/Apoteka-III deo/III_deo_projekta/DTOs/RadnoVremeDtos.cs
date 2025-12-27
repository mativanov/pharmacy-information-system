using System.ComponentModel.DataAnnotations;
using System;

namespace III_deo_projekta.DTOs
{
    public record RadnoVremeDto(
        int Id,
        string DanUNedelji, DateTime VremeOd, DateTime VremeDo);

    public record RadnoVremeUpsertDto([Required] string DanUNedelji, DateTime VremeOd, DateTime VremeDo);
}

