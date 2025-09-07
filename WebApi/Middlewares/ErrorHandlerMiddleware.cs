#region Usings
using Application.ErrorHandler;
using Newtonsoft.Json;
using System.Net;
#endregion

namespace WebApi.Middlewares
{
	public class ErrorHandlerMiddleware
	{
        #region Dependencias
        private readonly RequestDelegate _next;
        private readonly ILogger<ErrorHandlerMiddleware> _logger;
        #endregion

        #region Constructor
        public ErrorHandlerMiddleware(RequestDelegate next, ILogger<ErrorHandlerMiddleware> logger)
        {
            _next = next ?? throw new ArgumentNullException(nameof(next));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }
        #endregion

        #region Métodos
        #region Invoke
        public async Task Invoke(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception e)
            {
                await ManejadorExcepcionAsync(context, e, _logger);
            }
        }
        #endregion

        #region ManejadorExcepcionAsync
        private static async Task ManejadorExcepcionAsync(HttpContext context, Exception e, ILogger<ErrorHandlerMiddleware> logger)
        {
            object errores = null!;
            switch (e)
            {
                case HandlerException me:
                    logger.LogError(e, "Error handler");
                    errores = me._errores!;
                    logger.LogError(me._errores);
                    context.Response.StatusCode = (int)me._codigo;
                    break;

                case Exception ex:
                    logger.LogError(e, "Error server");
                    logger.LogError(e, ex.Message.ToString());
                    errores = ex.Message.ToString();
                    context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
                    break;
            }

            context.Response.ContentType = "application/json; charset=utf-8";

            if (errores != null)
            {
                var resultados = JsonConvert.SerializeObject(new { mensaje = errores });
                await context.Response.WriteAsync(resultados);
            }
        }
        #endregion
        #endregion
    }
}