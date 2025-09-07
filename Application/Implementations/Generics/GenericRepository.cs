#region Usings
using System.Linq.Expressions;
using Domain.Interfaces.Generics;
using Infraestructure.Persistence.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
#endregion

namespace Application.Implementations.Generics
{
	public class GenericRepository<T> : IGenericRepository<T> where T : class
    {
        #region Dependencias
        protected readonly AntifraudChallengeContext _context;
        #endregion

        #region Constructor
        public GenericRepository(AntifraudChallengeContext context)
        {
            _context = context;
        }
        #endregion

        #region Metodos
        #region Add
        public void Add(T entidad)
        {
            _context.Set<T>().Add(entidad);
        }
        #endregion

        #region Find
        public IEnumerable<T> Find(Expression<Func<T, bool>> expresion)
        {
            return _context.Set<T>().AsNoTracking().Where(expresion);
        }
        #endregion

        #region Update
        public void Update(T entidad)
        {
            _context.Set<T>().Update(entidad);
        }
        #endregion
        #endregion
    }
}