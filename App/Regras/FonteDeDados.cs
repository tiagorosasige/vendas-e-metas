namespace App.Regras
{
    public static class FonteDeDados
    {
        /// <summary>
        /// O padrão são os dados do ERP. Os de exemplo exigem as duas condições:
        /// ambiente de desenvolvimento E a variável DADOS_DE_EXEMPLO=1.
        /// </summary>
        public static bool UsarExemplo(bool desenvolvimento, string? variavel) =>
            desenvolvimento && variavel == "1";
    }
}
