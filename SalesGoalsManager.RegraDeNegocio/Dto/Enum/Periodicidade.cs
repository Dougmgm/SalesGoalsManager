using System.ComponentModel;

namespace SalesGoalsManager.RegraDeNegocio.Dto.Enum
{
    public enum Periodicidade
    {
        [Description("Diária")]
        Diaria = 1,

        [Description("Semanal")]
        Semanal = 2,

        [Description("Mensal")]
        Mensal = 3
    }
}
