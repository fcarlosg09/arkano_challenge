#region Usings
using Domain.Interfaces.Repositories;
#endregion

namespace Domain.Interfaces.Generics
{
	public interface IUnitOfWork
	{
        #region Methods
        ITransactionsRepository Transactions { get; }
        int Complete();
        Task<int> CompleteAsync(CancellationToken cancellationToken = default);
        #endregion
    }
}