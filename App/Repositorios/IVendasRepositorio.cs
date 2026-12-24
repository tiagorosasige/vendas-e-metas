using App.Models;
using App.Regras;

namespace App.Repositorios
{
    /// <summary>
    /// De onde o painel tira as vendas. Só tem leitura.
    /// Há duas versões: a do ERP (banco) e a de exemplo.
    /// </summary>
    public interface IVendasRepositorio
    {
        /// <summary>Total e quantidade de vendas de cada dia que teve venda.</summary>
        IReadOnlyList<TotalDoDia> ObterTotaisPorDia(Periodo periodo);

        /// <summary>Quanto cada vendedor vendeu no período.</summary>
        IReadOnlyList<VendasDoVendedor> ObterVendasPorVendedor(Periodo periodo);

        /// <summary>As vendas mais recentes do período.</summary>
        IReadOnlyList<VendaDoDia> ObterUltimasVendas(Periodo periodo, int quantidade);

        /// <summary>Quem teve venda de "inicio" (inclusive) até "fim" (exclusive), para a tela de metas.</summary>
        IReadOnlyList<Vendedor> ObterVendedoresComVenda(DateTime inicio, DateTime fim);

        /// <summary>Vendedores cadastrados, em ordem de nome e até o teto, para a tela de metas.</summary>
        IReadOnlyList<Vendedor> ObterVendedoresCadastrados();
    }
}
