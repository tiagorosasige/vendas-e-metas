using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using MongoDB.Driver;

namespace App.Controllers
{
    /// <summary>
    /// Se o banco falhar, mostra um aviso simples em vez da tela de erro técnica,
    /// que poderia expor dados da conexão.
    /// </summary>
    public class ErroDoBancoAttribute : ExceptionFilterAttribute
    {
        public override void OnException(ExceptionContext context)
        {
            var erro = context.Exception;
            if (erro is not (MongoException or TimeoutException or ArgumentException)) return;

            // Registra só o tipo do erro: a mensagem pode conter a conexão
            context.HttpContext.RequestServices.GetRequiredService<ILogger<ErroDoBancoAttribute>>()
                .LogError("Falha ao acessar o banco: {Tipo}", erro.GetType().Name);

            context.Result = new ViewResult { ViewName = "SemBanco", StatusCode = 503 };
            context.ExceptionHandled = true;
        }
    }
}
