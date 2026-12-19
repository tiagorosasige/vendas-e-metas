namespace App.Models
{
    /// <summary>O que a tela de metas mostra e recebe de volta. Os valores chegam como texto.</summary>
    public class MetasFormulario
    {
        public string? Mes { get; set; }
        public string? Empresa { get; set; }
        public List<LinhaDaMeta> Vendedores { get; set; } = new();
    }

    public class LinhaDaMeta
    {
        public string Id { get; set; } = "";
        public string? Nome { get; set; }
        public string? Valor { get; set; }
    }
}
