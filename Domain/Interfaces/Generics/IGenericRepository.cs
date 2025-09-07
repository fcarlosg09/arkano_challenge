#region Usings
using System.Linq.Expressions;
#endregion

namespace Domain.Interfaces.Generics
{
	public interface IGenericRepository<T> where T : class
    {
        #region Methods
        IEnumerable<T> Find(Expression<Func<T, bool>> expresion);
        void Add(T entity);
        void Update(T entity);
        #endregion
    }
}