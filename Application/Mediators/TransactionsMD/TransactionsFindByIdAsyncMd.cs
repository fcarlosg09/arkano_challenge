#region Usings
using Application.ErrorHandler;
using Domain.Dtos;
using Domain.Interfaces.Generics;
using FluentValidation;
using MediatR;
using static Utils.Enums.GenericItems;
#endregion

namespace Application.Mediators.TransactionsMD
{
    public class TransactionsFindByIdAsyncMd
    {
        #region Request
        public class TransactionsFindByIdAsyncMdCargar : IRequest<TransactionsDto>
        {
            public Guid TransactionExternalId { get; set; }
        }
        #endregion

        #region Validaciones Request
        public class EjecutaValidacion : AbstractValidator<TransactionsFindByIdAsyncMdCargar>
        {
            public EjecutaValidacion()
            {
                RuleFor(x => x.TransactionExternalId)
                    .NotEmpty().WithMessage("Hey, the transaction ID is required");
            }
        }
        #endregion

        #region Handler
        public class Manejador : IRequestHandler<TransactionsFindByIdAsyncMdCargar, TransactionsDto>
        {
            private readonly IUnitOfWork _unitOfWork;

            public Manejador(IUnitOfWork unitOfWork)
            {
                _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
            }

            public Task<TransactionsDto> Handle(TransactionsFindByIdAsyncMdCargar request, CancellationToken cancellationToken)
            {
                var transactionFind = _unitOfWork.Transactions.Find(x => x.TransactionExternalId == request.TransactionExternalId);
                var transaction = transactionFind.FirstOrDefault() ?? throw new HandlerException($"The transaction with ID {request.TransactionExternalId} was not found.");

                var output = new TransactionsDto
                {
                    TransactionExternalId = transaction.TransactionExternalId,
                    SourceAccountId = transaction.SourceAccountId,
                    TargetAccountId = transaction.TargetAccountId,
                    TransferTypeId = transaction.TransferTypeId,
                    Value = transaction.Value,
                    CreatedAt = transaction.CreatedAt,
                    Status = transaction.Status,
                    TransferTypeName = Enum.GetName(typeof(TransferTypes), transaction.TransferTypeId)
            };

                return Task.FromResult(output);
            }
        }
        #endregion
    }
}