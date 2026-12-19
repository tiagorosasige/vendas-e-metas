using App.Regras;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Driver;
using VendaERP.Core;

namespace App.Repositorios
{
    /// <summary>
    /// Grava as metas em uma coleção só do painel (PainelMetas).
    /// É o único lugar do painel que escreve no banco.
    /// </summary>
    public class MetasRepositorioMongo : IMetasRepositorio
    {
        private readonly DBAccess _db;

        public MetasRepositorioMongo(DBAccess db)
        {
            _db = db;
        }

        private IMongoCollection<Documento> Colecao => _db.GetCollection<Documento>("PainelMetas");

        public MetasDoMes? Obter(string mes)
        {
            var doc = Colecao.Find(d => d.Mes == mes).FirstOrDefault();

            return doc == null
                ? null
                : new MetasDoMes(doc.Mes, doc.Empresa,
                    doc.Vendedores.Select(v => new MetaDeVendedor(v.VendedorId, v.Nome, v.Valor)).ToList());
        }

        public void Salvar(MetasDoMes metas)
        {
            var doc = new Documento
            {
                Mes = metas.Mes,
                Empresa = metas.Empresa,
                Vendedores = metas.Vendedores
                    .Select(v => new Item { VendedorId = v.VendedorId, Nome = v.Nome, Valor = v.Valor })
                    .ToList()
            };

            // Um documento por mês: cria se não existir, substitui se existir
            Colecao.ReplaceOne(d => d.Mes == doc.Mes, doc, new ReplaceOptions { IsUpsert = true });
        }

        private class Documento
        {
            [BsonId]
            public string Mes { get; set; } = "";

            [BsonRepresentation(BsonType.Decimal128)]
            public decimal Empresa { get; set; }

            public List<Item> Vendedores { get; set; } = new();
        }

        private class Item
        {
            public string VendedorId { get; set; } = "";
            public string Nome { get; set; } = "";

            [BsonRepresentation(BsonType.Decimal128)]
            public decimal Valor { get; set; }
        }
    }
}
