using System.Globalization;

namespace App.Regras
{
    /// <summary>
    /// Um mês escolhido no painel, visto a partir do dia de hoje.
    /// </summary>
    public record Periodo(int Ano, int Mes, DateTime Hoje)
    {
        public const int MesesParaTras = 24;

        public DateTime Inicio => new(Ano, Mes, 1);
        public int DiasNoMes => DateTime.DaysInMonth(Ano, Mes);
        public bool EhMesAtual => Ano == Hoje.Year && Mes == Hoje.Month;

        /// <summary>Quantos dias do mês já chegaram (contando hoje).</summary>
        public int DiasDecorridos =>
            EhMesAtual ? Hoje.Day : Inicio > Hoje ? 0 : DiasNoMes;

        /// <summary>Primeiro instante que já NÃO entra na conta.</summary>
        public DateTime Fim => EhMesAtual ? Hoje.Date.AddDays(1) : Inicio.AddMonths(1);

        /// <summary>Texto usado no endereço, por exemplo 2026-12.</summary>
        public string Chave => Inicio.ToString("yyyy-MM", CultureInfo.InvariantCulture);

        /// <summary>
        /// Lê o mês do endereço. Se vier vazio, inválido ou fora do limite, usa o mês atual.
        /// </summary>
        public static Periodo Ler(string? texto, DateTime hoje, int mesesParaFrente = 0)
        {
            var atual = new DateTime(hoje.Year, hoje.Month, 1);

            bool valido = DateTime.TryParseExact(texto, "yyyy-MM", CultureInfo.InvariantCulture,
                              DateTimeStyles.None, out DateTime mes)
                          && mes >= atual.AddMonths(-MesesParaTras)
                          && mes <= atual.AddMonths(mesesParaFrente);

            if (!valido) mes = atual;

            return new Periodo(mes.Year, mes.Month, hoje.Date);
        }
    }
}
