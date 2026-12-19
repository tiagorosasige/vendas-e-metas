namespace App.Regras
{
    /// <summary>
    /// O banco guarda as datas em UTC. O painel usa o horário de Brasília,
    /// mesmo que o servidor esteja em outro fuso.
    /// </summary>
    public static class Horario
    {
        public const string Fuso = "America/Sao_Paulo";

        private static readonly TimeZoneInfo Brasilia = TimeZoneInfo.FindSystemTimeZoneById(Fuso);

        public static DateTime ParaUtc(DateTime local) =>
            TimeZoneInfo.ConvertTimeToUtc(DateTime.SpecifyKind(local, DateTimeKind.Unspecified), Brasilia);

        public static DateTime DeUtc(DateTime utc) =>
            TimeZoneInfo.ConvertTimeFromUtc(DateTime.SpecifyKind(utc, DateTimeKind.Utc), Brasilia);

        public static DateTime Hoje => DeUtc(DateTime.UtcNow).Date;
    }
}
