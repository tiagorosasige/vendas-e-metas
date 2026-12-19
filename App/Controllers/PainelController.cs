using App.Models;
using App.Regras;
using App.Repositorios;
using Microsoft.AspNetCore.Mvc;

namespace App.Controllers
{
    [ErroDoBanco]
    public class PainelController : Controller
    {
        private readonly IVendasRepositorio _vendas;
        private readonly IMetasRepositorio _metas;

        // O ASP.NET entrega os repositórios registrados no Program.cs
        public PainelController(IVendasRepositorio vendas, IMetasRepositorio metas)
        {
            _vendas = vendas;
            _metas = metas;
        }

        // mes vem do endereço, por exemplo /?mes=2026-11
        public IActionResult Index(string? mes)
        {
            var periodo = Periodo.Ler(mes, Horario.Hoje);

            var model = PainelViewModel.Montar(
                periodo,
                _metas.Obter(periodo.Chave),
                _vendas.ObterTotaisPorDia(periodo),
                _vendas.ObterVendasPorVendedor(periodo),
                periodo.EhMesAtual
                    ? _vendas.ObterUltimasVendas(periodo, 8).Where(v => v.Hora.Date == periodo.Hoje).ToList()
                    : new List<VendaDoDia>());

            model.DadosDeExemplo = _vendas is VendasRepositorioExemplo;

            // Abre Views/Painel/Index.cshtml com os dados
            return View(model);
        }
    }
}
