// Testes das regras do painel. Rode com:  dotnet run --project Testes
// Não usa biblioteca de testes nem banco de dados.
using App.Models;
using App.Regras;
using MongoDB.Bson;

int falhas = 0, total = 0;

void Conferir(string nome, bool certo)
{
    total++;
    if (!certo) falhas++;
    Console.WriteLine($"{(certo ? "ok    " : "FALHOU")} {nome}");
}

var hoje = new DateTime(2026, 12, 18);
var atual = Periodo.Ler(null, hoje);
var vazioDias = new List<TotalDoDia>();
var vazioVendas = new List<VendasDoVendedor>();
var vazioUltimas = new List<VendaDoDia>();

PainelViewModel Montar(Periodo p, MetasDoMes? metas, List<TotalDoDia>? dias = null, List<VendasDoVendedor>? vendas = null) =>
    PainelViewModel.Montar(p, metas, dias ?? vazioDias, vendas ?? vazioVendas, vazioUltimas);

// ---------- Meta ----------
var metas = new MetasDoMes("2026-12", 31_000m, new List<MetaDeVendedor>
{
    new("a", "Ana", 10_000m),
    new("b", "Bia", 5_000m)
});
var painel = Montar(atual, metas,
    new() { new(1, 6_000m, 3), new(18, 4_000m, 4) },
    new() { new("a", "Ana", 7_500m), new("c", "Caio", 2_500m) });

Conferir("meta: falta = meta - vendido no mês", painel.FaltaParaMeta == 21_000m);
Conferir("meta: diária = meta / dias do mês", painel.MetaDiaria == 1_000m);
Conferir("meta: percentual do vendedor", painel.Vendedores.Single(v => v.Nome == "Ana").Percentual == 75m);
Conferir("meta: vendedor sem meta aparece sem meta", painel.Vendedores.Single(v => v.Nome == "Caio").Meta == null);
Conferir("meta: vendedor com meta e sem venda aparece zerado", painel.Vendedores.Single(v => v.Nome == "Bia").Vendido == 0);
Conferir("meta: ultrapassada não fica negativa",
    Montar(atual, metas, new() { new(1, 40_000m, 1) }).FaltaParaMeta == 0);

var semMeta = Montar(atual, null, new() { new(1, 500m, 1) });
Conferir("meta: sem cadastro fica nula", semMeta.MetaDoMes == null && semMeta.MetaDiaria == 0 && semMeta.PercentualDaMeta == 0);

// ---------- Ticket médio ----------
Conferir("ticket: no mês atual é o de hoje", painel.TicketMedio == 1_000m && painel.NumeroDeVendas == 4);
Conferir("ticket: sem venda é zero, sem erro", Montar(atual, null).TicketMedio == 0);
var novembro = Periodo.Ler("2026-11", hoje);
Conferir("ticket: em mês passado é o do mês",
    Montar(novembro, null, new() { new(2, 300m, 1), new(3, 900m, 3) }).TicketMedio == 300m);

// ---------- Dias sem venda ----------
Conferir("dias: preenche até hoje", painel.TotaisPorDia.Count == 18 && painel.TotaisPorDia[1].Valor == 0);
Conferir("dias: conta os sem venda", painel.DiasSemVenda == 16);
Conferir("dias: hoje sem venda ainda não conta",
    Montar(atual, null, new() { new(1, 100m, 1) }).DiasSemVenda == 16);
Conferir("dias: mês passado conta o mês inteiro", Montar(novembro, null).DiasSemVenda == 30);

// ---------- Virada de mês ----------
var primeiroDeJaneiro = new DateTime(2027, 1, 1);
var janeiro = Periodo.Ler(null, primeiroDeJaneiro);
var dezembro = Periodo.Ler("2026-12", primeiroDeJaneiro);

Conferir("virada: dia 1 tem um dia decorrido", janeiro.Chave == "2027-01" && janeiro.DiasDecorridos == 1);
Conferir("virada: dezembro fecha com 31 dias", dezembro.DiasDecorridos == 31 && dezembro.Fim == primeiroDeJaneiro);
Conferir("virada: fevereiro bissexto", Periodo.Ler("2028-02", new DateTime(2028, 3, 1)).DiasNoMes == 29);
Conferir("virada: mês futuro volta para o atual no painel", Periodo.Ler("2027-02", primeiroDeJaneiro).Chave == "2027-01");
Conferir("virada: metas aceitam o mês que vem", Periodo.Ler("2027-02", primeiroDeJaneiro, 12).Chave == "2027-02");
Conferir("virada: texto inválido volta para o atual", Periodo.Ler("13/2026", hoje).Chave == "2026-12");

BsonDocument Datas(Periodo p) => ConsultasVendas.TotaisPorDia(p)[0]["$match"]["Data"].AsBsonDocument;
Conferir("virada: o mês começa à meia-noite de Brasília",
    Datas(dezembro)["$gte"].ToUniversalTime() == new DateTime(2026, 12, 1, 3, 0, 0, DateTimeKind.Utc));
Conferir("virada: e termina antes da meia-noite do mês seguinte",
    Datas(dezembro)["$lt"].ToUniversalTime() == new DateTime(2027, 1, 1, 3, 0, 0, DateTimeKind.Utc));
Conferir("virada: 31/12 às 23h de Brasília ainda é dezembro",
    Horario.DeUtc(new DateTime(2027, 1, 1, 2, 0, 0, DateTimeKind.Utc)).Month == 12);

// ---------- Consultas ----------
var status = ConsultasVendas.TotaisPorDia(atual)[0]["$match"]["Status"]["$in"].AsBsonArray.Select(s => s.AsString).ToList();
Conferir("consulta: orçamento e cancelado ficam fora",
    !status.Contains("Orçamento") && !status.Contains("Pedido Cancelado") && status.Contains("Pedido Faturado"));

var todas = ConsultasVendas.TotaisPorDia(atual)
    .Concat(ConsultasVendas.TotaisPorVendedor(atual))
    .Concat(ConsultasVendas.UltimasVendas(atual, 8));
Conferir("consulta: nenhuma etapa grava", todas.All(e => e.Names.First() is not ("$out" or "$merge")));

// ---------- Validação do formulário ----------
bool Le(string texto, decimal esperado) => RegrasDeMetas.TentarLerValor(texto, out var v) && v == esperado;
Conferir("valor: formatos brasileiros", Le("1500", 1500m) && Le("1.500,50", 1500.50m) && Le("R$ 300.000", 300_000m));
Conferir("valor: recusa o que é ambíguo ou inválido",
    new[] { "", "0", "-5", "1.5", "1,500.00", "abc", "9999999999" }.All(t => !RegrasDeMetas.TentarLerValor(t, out _)));

var equipe = new List<Vendedor> { new("a", "Ana"), new("b", "Bia") };
var boa = RegrasDeMetas.Validar("2026-12", "1.000", new (string, string?)[] { ("a", "400"), ("b", "") }, equipe);
Conferir("formulário: vendedor em branco fica sem meta", boa.Metas?.Vendedores.Count == 1);
Conferir("formulário: empresa é obrigatória",
    RegrasDeMetas.Validar("2026-12", "", Array.Empty<(string, string?)>(), equipe).Metas == null);
Conferir("formulário: recusa vendedor desconhecido",
    RegrasDeMetas.Validar("2026-12", "1000", new (string, string?)[] { ("x", "10") }, equipe).Metas == null);

// ---------- Fonte dos dados ----------
Conferir("dados: o padrão é o ERP", !FonteDeDados.UsarExemplo(true, null));
Conferir("dados: exemplo só em desenvolvimento com a variável igual a 1",
    FonteDeDados.UsarExemplo(true, "1") && !FonteDeDados.UsarExemplo(false, "1") && !FonteDeDados.UsarExemplo(true, "0"));

Console.WriteLine($"\n{total - falhas} de {total} testes passaram.");
return falhas == 0 ? 0 : 1;
