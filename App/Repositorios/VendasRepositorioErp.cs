using App.Models;
using App.Regras;
using MongoDB.Bson;
using MongoDB.Driver;
using VendaERP.Core;
using VendaERP.Core.Models;

namespace App.Repositorios
{
    /// <summary>Lê as vendas do ERP pelo DBAccess. SOMENTE LEITURA.</summary>
    public class VendasRepositorioErp : IVendasRepositorio
    {
        private readonly DBAccess _db;

        public VendasRepositorioErp(DBAccess db)
        {
            _db = db;
        }

        public IReadOnlyList<TotalDoDia> ObterTotaisPorDia(Periodo periodo) =>
            Agregar(ConsultasVendas.TotaisPorDia(periodo))
                .Select(d => new TotalDoDia(d["_id"].ToInt32(), Dinheiro(d, "Total"), d["Quantidade"].ToInt32()))
                .ToList();

        public IReadOnlyList<VendasDoVendedor> ObterVendasPorVendedor(Periodo periodo) =>
            Agregar(ConsultasVendas.TotaisPorVendedor(periodo))
                .Select(d =>
                {
                    var id = d["_id"].AsBsonDocument;
                    string nome = Texto(id, "Nome");
                    string chave = ConsultasVendas.ChaveDoVendedor(Texto(id, "PessoaID"), Texto(id, "UsuarioID"), nome);
                    return new VendasDoVendedor(chave, nome, Dinheiro(d, "Total"));
                })
                // O mesmo vendedor pode aparecer com o nome escrito de formas diferentes
                .GroupBy(v => v.Id)
                .Select(g => new VendasDoVendedor(
                    g.Key,
                    g.Select(v => v.Nome).FirstOrDefault(n => n != "") ?? "Sem vendedor",
                    g.Sum(v => v.Vendido)))
                .ToList();

        public IReadOnlyList<VendaDoDia> ObterUltimasVendas(Periodo periodo, int quantidade) =>
            Agregar(ConsultasVendas.UltimasVendas(periodo, quantidade))
                .Select(d => new VendaDoDia(
                    Horario.DeUtc(d["Data"].ToUniversalTime()),
                    Texto(d, "Cliente") is { Length: > 0 } cliente ? cliente : "Consumidor",
                    Texto(d, "Vendedor"),
                    Dinheiro(d, "ValorFinal")))
                .ToList();

        public IReadOnlyList<Vendedor> ObterVendedoresComVenda(DateTime inicio, DateTime fim) =>
            Agregar(ConsultasVendas.VendedoresComVenda(inicio, fim))
                .Select(d =>
                {
                    var id = d["_id"].AsBsonDocument;
                    string nome = Texto(id, "Nome");
                    return new Vendedor(ConsultasVendas.ChaveDoVendedor(Texto(id, "PessoaID"), Texto(id, "UsuarioID"), nome), nome);
                })
                // O mesmo vendedor pode aparecer com o nome escrito de formas diferentes
                .GroupBy(v => v.Id)
                .Select(g => new Vendedor(g.Key, g.Select(v => v.Nome).FirstOrDefault(n => n != "") ?? "Sem vendedor"))
                .ToList();

        public IReadOnlyList<Vendedor> ObterVendedoresCadastrados() =>
            _db._repositoryPessoa.Collection
                .Find(p => p.Vendedor)
                .SortBy(p => p.NomeFantasia)
                .Limit(ConsultasVendas.VendedoresMaximo)
                .Project(Builders<DtoPessoa>.Projection.Include(p => p.NomeFantasia))
                .ToList()
                .Select(d => new Vendedor(d["_id"].ToString()!, Texto(d, "NomeFantasia")))
                .Where(v => v.Nome != "")
                .ToList();

        private List<BsonDocument> Agregar(BsonDocument[] etapas)
        {
            PipelineDefinition<DtoVenda, BsonDocument> consulta = etapas;
            return _db._repositoryVenda.Collection.Aggregate(consulta).ToList();
        }

        private static string Texto(BsonDocument d, string campo) =>
            d.TryGetValue(campo, out var v) && v.IsString ? v.AsString.Trim() : "";

        private static decimal Dinheiro(BsonDocument d, string campo) =>
            d.TryGetValue(campo, out var v) && v.IsNumeric ? Math.Round(v.ToDecimal(), 2) : 0;
    }
}
