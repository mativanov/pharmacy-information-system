using System.ComponentModel.DataAnnotations;
using System;

namespace III_deo_projekta.DTOs
{
    public record OblikPakovanjaDto(
        int Id,
        DateTime RokTrajanja,[Required] string NacinCuvanja,[Required] string Ambalaza,[Required] string VelicinaPakovanja, decimal KolicinaAktivneSupstance,[Required] string JedinicaMere);

    public record OblikPakovanjaUpsertDto(DateTime RokTrajanja,[Required] string NacinCuvanja,[Required] string Ambalaza,[Required] string VelicinaPakovanja, decimal KolicinaAktivneSupstance,[Required] string JedinicaMere);
}

