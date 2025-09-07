#region Usings
using Domain.Dtos;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Application.Mediators.TransactionsMD;
using Application.ErrorHandler;
#endregion

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    public class TransactionsController : Controller
    {
        #region Dependencias
        private readonly IMediator _mediator;
        #endregion

        #region Constructor
        public TransactionsController(IMediator mediator)
        {
            _mediator = mediator ?? throw new ArgumentNullException(nameof(mediator));
        }
        #endregion

        #region EndPoints
        #region Create
        [HttpPost]
        public async Task<ResponseGenericDto> Create([FromBody] TransactionsCreateAsyncMd.TransactionsCreateAsyncMdCargar parametros)
        {
            var validador = new TransactionsCreateAsyncMd.EjecutaValidacion();
            var result = validador.Validate(parametros);

            if (!result.IsValid)
            {
                string? error = result.Errors.FirstOrDefault()?.ErrorMessage;
                throw new HandlerException(error);
            }

            return await _mediator.Send(parametros);
        }
        #endregion

        #region FindById
        [HttpGet("FindById/{id}")]
        public async Task<TransactionsDto> FindById(Guid id)
        {
            TransactionsFindByIdAsyncMd.TransactionsFindByIdAsyncMdCargar parametrosValidacion = new()
            {
                TransactionExternalId = id
            };

            TransactionsFindByIdAsyncMd.EjecutaValidacion validador = new();
            var result = validador.Validate(parametrosValidacion);
            if (!result.IsValid)
            {
                string? error = result.Errors.FirstOrDefault()!.ErrorMessage;
                throw new HandlerException(error);
            }

            return await _mediator.Send(parametrosValidacion);
        }
        #endregion
        #endregion
    }
}