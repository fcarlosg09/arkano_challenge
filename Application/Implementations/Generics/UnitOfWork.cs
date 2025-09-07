#region Usings
using Application.Implementations.Repositories;
using Domain.Interfaces.Generics;
using Domain.Interfaces.Repositories;
using Infraestructure.Persistence.Dapper;
using Infraestructure.Persistence.EntityFrameworkCore;
using Microsoft.Extensions.Options;
#endregion

namespace Application.Implementations.Generics
{
	public class UnitOfWork : IUnitOfWork
    {
        #region Dependencias
        private readonly AntifraudChallengeContext _context;
        #endregion

        #region Constructor
        public UnitOfWork(AntifraudChallengeContext context, IOptions<ConnectionConfiguration> configuracion)
        {
            _context = context;
            FactoryConnection = new FactoryConnection(configuracion);
            Transactions = new TransactionsRepository(_context);
        }
        #endregion

        #region Repositorios
        public IFactoryConnection FactoryConnection { get; private set; }
        public ITransactionsRepository Transactions { get; private set; }
        #endregion

        #region Metodos
        #region Complete
        public int Complete()
        {
            return _context.SaveChanges();
        }
        #endregion

        #region CompleteAsync
        public async Task<int> CompleteAsync(CancellationToken cancellationToken = default)
        {
            return await _context.SaveChangesAsync(cancellationToken);
        }
        #endregion

        #region Dispose
        public void Dispose()
        {
            _context.Dispose();
        }
        #endregion
        #endregion
    }
}