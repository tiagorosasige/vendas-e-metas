using System.Globalization;
using App.Models;
using App.Regras;
using App.Repositorios;
using Microsoft.AspNetCore.Mvc;

namespace App.Controllers
{
    [ErroDoBanco]
    public class MetasController : Controller
    {
        private const int MesesParaFrente = 12;

        private readonly IVendasRepositorio _vendas;
        private readonly IMetasRepositorio _metas;

        public MetasController(IVendasRepositorio vendas, IMetasRepositorio metas)
        {
            _vendas = vendas;
            _metas = metas;
        }

        // Mostra o formulário, preenchido com o que já foi cadastrado
        [HttpGet]
        public IActionResult Index(string? mes)
        {
            var periodo = Periodo.Ler(mes, Horario.Hoje, MesesParaFrente);
            var salvas = _metas.Obter(periodo.Chave);
            var br = new CultureInfo("pt-BR");

            var formulario = new MetasFormulario
            {
                Mes = periodo.Chave,
                Empresa = salvas?.Empresa.ToString("N2", br),
                Vendedores = Conhecidos(periodo, salvas)
                    .Select(v => new LinhaDaMeta
                    {
                        Id = v.Id,
                        Nome = v.Nome,
                        Valor = salvas?.Vendedores.FirstOrDefault(m => m.VendedorId == v.Id)?.Valor.ToString("N2", br)
                    })
                    .ToList()
            };

            return View(formulario);
        }

        // Recebe o formulário. O token impede envios feitos por outros sites.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Index(MetasFormulario formulario)
        {
            var periodo = Periodo.Ler(formulario.Mes, Horario.Hoje, MesesParaFrente);

            // Mês adulterado ou fora do limite: não grava no mês errado
            if (periodo.Chave != formulario.Mes) return BadRequest();

            // Os vendedores e seus nomes vêm do sistema, não do que o navegador enviou
            var conhecidos = Conhecidos(periodo, _metas.Obter(periodo.Chave));

            var resultado = RegrasDeMetas.Validar(
                periodo.Chave,
                formulario.Empresa,
                formulario.Vendedores.Select(l => (l.Id, l.Valor)),
                conhecidos);

            if (resultado.Metas == null)
            {
                for (int i = 0; i < formulario.Vendedores.Count; i++)
                {
                    var linha = formulario.Vendedores[i];
                    linha.Nome = conhecidos.FirstOrDefault(v => v.Id == linha.Id)?.Nome;
                    if (resultado.Erros.TryGetValue(linha.Id, out var erro))
                        ModelState.AddModelError($"Vendedores[{i}].Valor", erro);
                }

                if (resultado.Erros.TryGetValue("Empresa", out var erroDaEmpresa))
                    ModelState.AddModelError("Empresa", erroDaEmpresa);
                if (resultado.Erros.TryGetValue("Vendedores", out var erroGeral))
                    ModelState.AddModelError("", erroGeral);

                return View(formulario);
            }

            _metas.Salvar(resultado.Metas);
            TempData["Aviso"] = "Metas salvas.";

            // Redireciona para que recarregar a página não envie de novo
            return RedirectToAction(nameof(Index), new { mes = periodo.Chave });
        }

        // Cadastrados + quem vendeu neste mês e nos dois anteriores + quem já tem meta
        private List<Vendedor> Conhecidos(Periodo periodo, MetasDoMes? salvas)
        {
            var todos = _vendas.ObterVendedoresCadastrados().ToList();

            for (int atras = 0; atras <= 2; atras++)
            {
                var mes = periodo.Inicio.AddMonths(-atras);
                var recente = new Periodo(mes.Year, mes.Month, periodo.Hoje);
                todos.AddRange(_vendas.ObterVendasPorVendedor(recente).Select(v => new Vendedor(v.Id, v.Nome)));
            }

            if (salvas != null)
                todos.AddRange(salvas.Vendedores.Select(m => new Vendedor(m.VendedorId, m.Nome)));

            return todos
                .Where(v => v.Id != "") // vendas sem vendedor não recebem meta
                .GroupBy(v => v.Id)
                .Select(g => g.First())
                .OrderBy(v => v.Nome)
                .ToList();
        }
    }
}
