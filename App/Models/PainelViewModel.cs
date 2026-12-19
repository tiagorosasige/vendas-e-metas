using App.Regras;

namespace App.Models
{
    // Um "record" é um jeito curto de criar uma classe que só guarda dados.
    public record TotalDoDia(int Dia, decimal Valor, int Quantidade);

    public record VendasDoVendedor(string Id, string Nome, decimal Vendido);

    public record VendedorDoMes(string Nome, decimal Vendido, decimal? Meta)
    {
        public decimal Percentual => Meta > 0 ? Vendido / Meta.Value * 100 : 0;
    }

    public record VendaDoDia(DateTime Hora, string Cliente, string Vendedor, decimal Valor);

    /// <summary>
    /// Tudo o que a tela do painel precisa mostrar.
    /// As contas ficam aqui, para a tela só se preocupar em desenhar.
    ///
    /// No mês atual, os cartões mostram os números de HOJE.
    /// Em um mês passado, mostram os números do MÊS inteiro.
    /// </summary>
    public class PainelViewModel
    {
        public Periodo Periodo { get; private init; } = null!;
        public decimal? MetaDoMes { get; private init; }
        public bool DadosDeExemplo { get; set; }

        /// <summary>Um item para cada dia que já chegou, inclusive os sem venda (valor zero).</summary>
        public IReadOnlyList<TotalDoDia> TotaisPorDia { get; private init; } = new List<TotalDoDia>();
        public IReadOnlyList<VendedorDoMes> Vendedores { get; private init; } = new List<VendedorDoMes>();
        public IReadOnlyList<VendaDoDia> UltimasVendas { get; private init; } = new List<VendaDoDia>();

        private IEnumerable<TotalDoDia> DiasDoDestaque =>
            Periodo.EhMesAtual ? TotaisPorDia.Where(t => t.Dia == Periodo.Hoje.Day) : TotaisPorDia;

        public decimal VendidoEmDestaque => DiasDoDestaque.Sum(t => t.Valor);
        public int NumeroDeVendas => DiasDoDestaque.Sum(t => t.Quantidade);
        public decimal TicketMedio => NumeroDeVendas > 0 ? VendidoEmDestaque / NumeroDeVendas : 0;

        public decimal VendidoNoMes => TotaisPorDia.Sum(t => t.Valor);
        public decimal FaltaParaMeta => Math.Max(0, (MetaDoMes ?? 0) - VendidoNoMes);
        public decimal PercentualDaMeta => MetaDoMes > 0 ? VendidoNoMes / MetaDoMes.Value * 100 : 0;
        public decimal MetaDiaria => (MetaDoMes ?? 0) / Periodo.DiasNoMes;

        /// <summary>Dias já encerrados sem nenhuma venda (hoje ainda não conta).</summary>
        public int DiasSemVenda => TotaisPorDia.Count(t =>
            t.Quantidade == 0 && !(Periodo.EhMesAtual && t.Dia == Periodo.Hoje.Day));

        /// <summary>Junta as vendas com as metas e completa os dias que faltam.</summary>
        public static PainelViewModel Montar(
            Periodo periodo,
            MetasDoMes? metas,
            IReadOnlyList<TotalDoDia> diasComVenda,
            IReadOnlyList<VendasDoVendedor> vendas,
            IReadOnlyList<VendaDoDia> ultimas)
        {
            var dias = Enumerable.Range(1, periodo.DiasDecorridos)
                .Select(d => diasComVenda.FirstOrDefault(t => t.Dia == d) ?? new TotalDoDia(d, 0, 0))
                .ToList();

            var metasPorVendedor = metas?.Vendedores.ToDictionary(m => m.VendedorId)
                                   ?? new Dictionary<string, MetaDeVendedor>();

            // Quem vendeu (com ou sem meta)...
            var vendedores = vendas
                .Select(v => new VendedorDoMes(v.Nome, v.Vendido,
                    metasPorVendedor.TryGetValue(v.Id, out var meta) ? meta.Valor : null))
                .ToList();

            // ...mais quem tem meta e ainda não vendeu
            vendedores.AddRange(metasPorVendedor.Values
                .Where(m => vendas.All(v => v.Id != m.VendedorId))
                .Select(m => new VendedorDoMes(m.Nome, 0, m.Valor)));

            return new PainelViewModel
            {
                Periodo = periodo,
                MetaDoMes = metas?.Empresa,
                TotaisPorDia = dias,
                Vendedores = vendedores.OrderByDescending(v => v.Vendido).ToList(),
                UltimasVendas = ultimas
            };
        }
    }
}
