#region Usings
using Microsoft.Extensions.Options;
using Npgsql;
using System.Data;
#endregion

namespace Infraestructure.Persistence.Dapper
{
	public class FactoryConnection : IFactoryConnection
    {
        #region Dependencias
        private IDbConnection? _connection;
        private readonly IOptions<ConnectionConfiguration> _configuracion;
        #endregion

        #region Constructor
        public FactoryConnection(IOptions<ConnectionConfiguration> configuracion)
        {
            _configuracion = configuracion ?? throw new ArgumentNullException(nameof(configuracion)); ;
        }
        #endregion

        #region Métodos
        #region CloseConnection
        public void CloseConnection()
        {
            if (_connection != null && _connection.State == ConnectionState.Open)
            {
                _connection.Close();
            }
        }
        #endregion

        #region GetConnection
        public IDbConnection GetConnection()
        {
            _connection ??= new NpgsqlConnection(_configuracion.Value.ConnectionDatabase);

            if (_connection.State != ConnectionState.Open)
            {
                _connection.Open();
            }

            return _connection;
        }
        #endregion
        #endregion
    }
}