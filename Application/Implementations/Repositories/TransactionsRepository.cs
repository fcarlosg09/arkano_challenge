#region Usings
using Application.Implementations.Generics;
using Domain.Entities;
using Domain.Interfaces.Repositories;
using Infraestructure.Persistence.EntityFrameworkCore;
#endregion

namespace Application.Implementations.Repositories
{
	public class TransactionsRepository : GenericRepository<Transactions>, ITransactionsRepository
	{
        #region Builder
        public TransactionsRepository(AntifraudChallengeContext context) : base(context)
		{
            
		}
        #endregion
    }
}