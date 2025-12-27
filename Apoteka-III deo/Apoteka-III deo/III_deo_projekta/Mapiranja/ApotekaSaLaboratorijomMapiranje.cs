using FluentNHibernate.Mapping;
using III_deo_projekta.Entiteti;

namespace III_deo_projekta.Mapiranja
{
    public class ApotekaSaLaboratorijomMapiranje : ClassMap<ApotekaSaLaboratorijom>
    {
        public ApotekaSaLaboratorijomMapiranje()
        {
            Table("APOTEKA_SA_LABORATORIJOM");

            Id(x => x.Id, "ID_PRODAJNA_JEDINICA").GeneratedBy.Foreign("ProdajnaJedinica");

            HasOne(x => x.ProdajnaJedinica).Constrained();
        }
    }
}
