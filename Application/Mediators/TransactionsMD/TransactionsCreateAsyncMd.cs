#region Usings
using Application.ErrorHandler;
using Domain.Dtos;
using Domain.Entities;
using Domain.Interfaces.Generics;
using Domain.Interfaces.Services.Kafka;
using Domain.Models;
using FluentValidation;
using MediatR;
using Utils.Functions;
using static Utils.Enums.GenericItems;
#endregion

namespace Application.Mediators.TransactionsMD
{
	public class TransactionsCreateAsyncMd
	{
        #region Request
        public class TransactionsCreateAsyncMdCargar : TransactionCreateModel, IRequest<ResponseGenericDto> { }
        #endregion

        #region Validaciones Request
        public class EjecutaValidacion : AbstractValidator<TransactionsCreateAsyncMdCargar>
        {
            public EjecutaValidacion()
            {
                RuleFor(x => x.SourceAccountId)
            .NotEmpty().WithMessage("Hey, the source account ID is required");

                RuleFor(x => x.TargetAccountId)
                    .NotEmpty().WithMessage("Hey, the target account ID is required")
                    .NotEqual(x => x.SourceAccountId).WithMessage("Hey, the source and target accounts cannot be the same");

                RuleFor(x => x.TransferTypeId)
                    .GreaterThan(0).WithMessage("Hey, the transfer type must be greater than 0");

                RuleFor(x => x.Value)
                    .GreaterThan(0).WithMessage("Hey, the transaction value must be greater than 0");
            }
        }
        #endregion

        public class Manejador : IRequestHandler<TransactionsCreateAsyncMdCargar, ResponseGenericDto>
        {
            #region Dependencias
            private readonly IUnitOfWork _unitOfWork;
            private readonly ITransactionPublisher _publisher;
            #endregion

            #region Constructor
            public Manejador(IUnitOfWork unitOfWork, ITransactionPublisher publisher)
            {
                _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
                _publisher = publisher ?? throw new ArgumentNullException(nameof(publisher));
            }
            #endregion

            #region Método
            public async Task<ResponseGenericDto> Handle(TransactionsCreateAsyncMdCargar request, CancellationToken cancellationToken)
            {
                Transactions transaction = new()
                {
                    SourceAccountId = request.SourceAccountId,
                    TargetAccountId = request.TargetAccountId,
                    TransactionExternalId = new Guid(),
                    Value = request.Value,
                    CreatedAt = GenericFunctions.GetDatetimeNow(),
                    Status = GenericFunctions.GetEnumMemberValue(TransactionsStatus.Pending),
                    TransferTypeId = request.TransferTypeId
                };

                _unitOfWork.Transactions.Add(transaction);
                int complete = _unitOfWork.Complete();
                if(complete == 0)
                {
                    throw new HandlerException("The transfer could not be made, please try again later.");
                }

                await _publisher.PublishTransactionAsync(transaction);

                ResponseGenericDto response = new()
                {
                    message = "The transfer was made successfully and will be in the validation process.",
                    data = transaction.TransactionExternalId
                };

                return response;
            }
            #endregion
        }
    }
}