using App.Models;
using App.Regras;

namespace App.Repositorios
{
    /// <summary>
    /// Dados de EXEMPLO, com nomes fictícios. Nada aqui vem do banco.
    /// Os valores são sempre os mesmos, e os totais batem entre si.
    /// </summary>
    public class VendasRepositorioExemplo : IVendasRepositorio
    {
        public static readonly IReadOnlyList<Vendedor> Equipe = new List<Vendedor>
        {
            new("ana", "Ana Exemplo"),
            new("bruno", "Bruno Teste"),
            new("carla", "Carla Modelo"),
            new("diego", "Diego Amostra"),
            new("elisa", "Elisa Fictícia")
        };

        public IReadOnlyList<Vendedor> ObterVendedoresCadastrados() => Equipe;

        public IReadOnlyList<Vendedor> ObterVendedoresComVenda(DateTime inicio, DateTime fim) => Equipe;

        public IReadOnlyList<TotalDoDia> ObterTotaisPorDia(Periodo periodo)
        {
            decimal[] valores = { 8450m, 11200m, 9780m, 12640m, 10310m, 6920m, 7580m, 13150m, 9040m, 10870m };
            var totais = new List<TotalDoDia>();

            for (int dia = 1; dia <= periodo.DiasDecorridos; dia++)
            {
                var data = new DateTime(periodo.Ano, periodo.Mes, dia);

                if (data == periodo.Hoje)
                {
                    var vendas = VendasDe(data);
                    totais.Add(new TotalDoDia(dia, vendas.Sum(v => v.Valor), vendas.Count));
                }
                else if (data.DayOfWeek != DayOfWeek.Sunday) // domingo a loja não abre
                {
                    totais.Add(new TotalDoDia(dia, valores[(dia - 1) % valores.Length], 11));
                }
            }

            return totais;
        }

        public IReadOnlyList<VendasDoVendedor> ObterVendasPorVendedor(Periodo periodo)
        {
            decimal total = ObterTotaisPorDia(periodo).Sum(t => t.Valor);
            decimal[] fatias = { 0.31m, 0.26m, 0.19m, 0.14m };
            var valores = fatias.Select(f => Math.Round(total * f, 2)).ToList();
            valores.Add(total - valores.Sum()); // o que sobrou

            return Equipe.Select((v, i) => new VendasDoVendedor(v.Id, v.Nome, valores[i])).ToList();
        }

        public IReadOnlyList<VendaDoDia> ObterUltimasVendas(Periodo periodo, int quantidade) =>
            periodo.EhMesAtual
                ? VendasDe(periodo.Hoje).OrderByDescending(v => v.Hora).Take(quantidade).ToList()
                : new List<VendaDoDia>();

        private static List<VendaDoDia> VendasDe(DateTime dia)
        {
            VendaDoDia Venda(int hora, int minuto, string cliente, string vendedor, decimal valor) =>
                new(dia.Date.AddHours(hora).AddMinutes(minuto), cliente, vendedor, valor);

            return new List<VendaDoDia>
            {
                Venda(8, 12, "Mercado Girassol", "Ana Exemplo", 1280.50m),
                Venda(8, 47, "Padaria Trigo Bom", "Bruno Teste", 342.90m),
                Venda(9, 5, "Oficina Roda Viva", "Carla Modelo", 918.00m),
                Venda(9, 38, "Papelaria Lápis Azul", "Ana Exemplo", 156.40m),
                Venda(10, 2, "Construtora Pedra Lisa", "Diego Amostra", 2450.00m),
                Venda(10, 41, "Floricultura Jasmim", "Elisa Fictícia", 215.75m),
                Venda(11, 16, "Restaurante Sabor da Serra", "Bruno Teste", 874.30m),
                Venda(11, 54, "Clínica Bem Viver", "Ana Exemplo", 1032.00m),
                Venda(13, 20, "Pet Shop Focinho", "Carla Modelo", 489.60m),
                Venda(14, 3, "Academia Pulso", "Bruno Teste", 765.00m),
                Venda(14, 48, "Loja Vento Norte", "Diego Amostra", 398.20m),
                Venda(15, 25, "Hotel Lago Claro", "Ana Exemplo", 1896.00m)
            };
        }
    }
}
