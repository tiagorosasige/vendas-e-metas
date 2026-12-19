using System.Globalization;
using System.Text.RegularExpressions;

namespace App.Regras
{
    public record Vendedor(string Id, string Nome);

    public record MetaDeVendedor(string VendedorId, string Nome, decimal Valor);

    /// <summary>As metas de um mês: a da empresa e a de cada vendedor.</summary>
    public record MetasDoMes(string Mes, decimal Empresa, IReadOnlyList<MetaDeVendedor> Vendedores);

    /// <summary>Resultado da validação: ou vem a meta pronta, ou vêm os erros por campo.</summary>
    public record ResultadoDasMetas(MetasDoMes? Metas, IReadOnlyDictionary<string, string> Erros);

    public static class RegrasDeMetas
    {
        public const decimal ValorMaximo = 1_000_000_000m;

        // Aceita 1500, 1500,50, 1.500,50 e R$ 1.500. Recusa 1.5 e 1,500.50.
        private static readonly Regex Formato =
            new(@"^(R\$\s*)?([0-9]{1,3}(\.[0-9]{3})+|[0-9]+)(,[0-9]{1,2})?$");

        public static bool TentarLerValor(string? texto, out decimal valor)
        {
            valor = 0;
            texto = texto?.Trim() ?? "";
            if (!Formato.IsMatch(texto)) return false;

            string numero = texto.Replace("R$", "").Trim().Replace(".", "").Replace(',', '.');

            return decimal.TryParse(numero, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out valor)
                   && valor > 0 && valor <= ValorMaximo;
        }

        /// <summary>
        /// Valida o que veio do formulário. A meta da empresa é obrigatória; a do vendedor
        /// pode ficar vazia. Só são aceitos vendedores que o sistema conhece.
        /// </summary>
        public static ResultadoDasMetas Validar(
            string mes,
            string? empresa,
            IEnumerable<(string Id, string? Valor)> informadas,
            IReadOnlyList<Vendedor> conhecidos)
        {
            const string Ajuda = "Informe um valor maior que zero, como 50.000,00.";
            var erros = new Dictionary<string, string>();

            if (!TentarLerValor(empresa, out decimal metaDaEmpresa))
                erros["Empresa"] = Ajuda;

            var metas = new Dictionary<string, MetaDeVendedor>();

            foreach (var (id, texto) in informadas)
            {
                if (string.IsNullOrWhiteSpace(texto)) continue;

                var vendedor = conhecidos.FirstOrDefault(v => v.Id == id);

                if (vendedor == null)
                    erros["Vendedores"] = "Há um vendedor desconhecido no formulário. Recarregue a página.";
                else if (!TentarLerValor(texto, out decimal valor))
                    erros[id] = Ajuda;
                else
                    metas[id] = new MetaDeVendedor(id, vendedor.Nome, valor);
            }

            return erros.Count > 0
                ? new ResultadoDasMetas(null, erros)
                : new ResultadoDasMetas(new MetasDoMes(mes, metaDaEmpresa, metas.Values.ToList()), erros);
        }
    }
}
