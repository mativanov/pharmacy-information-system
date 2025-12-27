using System.Collections.Generic;

namespace III_deo_projekta.DTOs
{
    public record ApotekarskaUstanovaDto(int Id, IReadOnlyCollection<ProdajnaJedinicaSummaryDto> ProdajneJedinice);
}
