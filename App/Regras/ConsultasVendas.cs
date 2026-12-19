using MongoDB.Bson;

namespace App.Regras
{
    /// <summary>
    /// As consultas (agregações) que o MongoDB executa. O banco faz as somas;
    /// para o app só chegam os totais. Nenhuma etapa grava nada.
    /// </summary>
    public static class ConsultasVendas
    {
        /// <summary>
        /// Só pedidos contam. Orçamento e Pedido Cancelado ficam de fora.
        /// (Os textos são os mesmos da classe StatusVenda do VendaERP.Core.)
        /// </summary>
        public static readonly string[] StatusDePedido =
        {
            "Pedido",
            "Pedido Faturado",
            "Pedido Aprovado Sem Faturamento",
            "Pedido Nao Faturado",
            "Pedido Pré-Faturado"
        };

        private static BsonDocument Filtro(Periodo periodo) => new("$match", new BsonDocument
        {
            { "Data", new BsonDocument
                {
                    { "$gte", new BsonDateTime(Horario.ParaUtc(periodo.Inicio)) },
                    { "$lt", new BsonDateTime(Horario.ParaUtc(periodo.Fim)) }
                }
            },
            { "Status", new BsonDocument("$in", new BsonArray(StatusDePedido)) }
        });

        public static BsonDocument[] TotaisPorDia(Periodo periodo) => new[]
        {
            Filtro(periodo),
            new BsonDocument("$group", new BsonDocument
            {
                { "_id", new BsonDocument("$dayOfMonth",
                    new BsonDocument { { "date", "$Data" }, { "timezone", Horario.Fuso } }) },
                { "Total", new BsonDocument("$sum", "$ValorFinal") },
                { "Quantidade", new BsonDocument("$sum", 1) }
            })
        };

        public static BsonDocument[] TotaisPorVendedor(Periodo periodo) => new[]
        {
            Filtro(periodo),
            new BsonDocument("$group", new BsonDocument
            {
                { "_id", new BsonDocument
                    {
                        { "PessoaID", "$VendedorPessoaID" },
                        { "UsuarioID", "$VendedorID" },
                        { "Nome", "$Vendedor" }
                    }
                },
                { "Total", new BsonDocument("$sum", "$ValorFinal") }
            })
        };

        public static BsonDocument[] UltimasVendas(Periodo periodo, int quantidade) => new[]
        {
            Filtro(periodo),
            new BsonDocument("$sort", new BsonDocument("Data", -1)),
            new BsonDocument("$limit", quantidade),
            new BsonDocument("$project", new BsonDocument
            {
                { "Data", 1 }, { "Cliente", 1 }, { "Vendedor", 1 }, { "ValorFinal", 1 }
            })
        };

        /// <summary>Código que identifica o vendedor: pessoa, ou usuário, ou o nome.</summary>
        public static string ChaveDoVendedor(string? pessoaId, string? usuarioId, string? nome)
        {
            if (!string.IsNullOrWhiteSpace(pessoaId)) return pessoaId;
            if (!string.IsNullOrWhiteSpace(usuarioId)) return usuarioId;
            return nome?.Trim() ?? "";
        }
    }
}
