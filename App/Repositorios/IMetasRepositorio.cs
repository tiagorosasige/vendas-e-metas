using System.Collections.Concurrent;
using App.Regras;

namespace App.Repositorios
{
    public interface IMetasRepositorio
    {
        /// <summary>Metas do mês (formato 2026-12), ou null se ninguém cadastrou.</summary>
        MetasDoMes? Obter(string mes);

        void Salvar(MetasDoMes metas);
    }

    /// <summary>
    /// Metas do modo de exemplo: ficam só na memória e somem quando o app reinicia.
    /// O mês atual já vem preenchido; os outros mostram o convite para cadastrar.
    /// </summary>
    public class MetasRepositorioExemplo : IMetasRepositorio
    {
        private readonly ConcurrentDictionary<string, MetasDoMes> _metas = new();

        public MetasRepositorioExemplo()
        {
            decimal[] valores = { 80_000m, 70_000m, 60_000m, 50_000m, 40_000m };
            var vendedores = VendasRepositorioExemplo.Equipe
                .Select((v, i) => new MetaDeVendedor(v.Id, v.Nome, valores[i]))
                .ToList();

            Salvar(new MetasDoMes(Horario.Hoje.ToString("yyyy-MM"), 300_000m, vendedores));
        }

        public MetasDoMes? Obter(string mes) => _metas.TryGetValue(mes, out var metas) ? metas : null;

        public void Salvar(MetasDoMes metas) => _metas[metas.Mes] = metas;
    }
}
