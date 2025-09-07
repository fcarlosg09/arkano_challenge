#region Usings
using System.Net;
#endregion

namespace Application.ErrorHandler
{
	public class HandlerException : Exception
    {
        #region Propiedades
        public HttpStatusCode _codigo { get; set; }
        public string? _errores { get; set; }
        #endregion

        #region Constructor
        public HandlerException(string? errores, HttpStatusCode codigo = HttpStatusCode.BadRequest)
        {
            _codigo = codigo;
            _errores = errores;
        }
        #endregion

        #region Métodos
        public string Errores
        {
            get { return _errores!; }
        }

        public HttpStatusCode Codigo
        {
            get { return _codigo; }
        }
        #endregion
    }
}