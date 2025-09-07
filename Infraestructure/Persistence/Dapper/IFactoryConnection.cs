#region Usings
using System.Data;
#endregion

namespace Infraestructure.Persistence.Dapper
{
	public interface IFactoryConnection
	{
        #region Métodos
        void CloseConnection();
        IDbConnection GetConnection();
        #endregion
    }
}