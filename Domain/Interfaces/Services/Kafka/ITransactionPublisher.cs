#region Usings
using Domain.Entities;
#endregion

namespace Domain.Interfaces.Services.Kafka
{
	public interface ITransactionPublisher
	{
        #region Methods
        Task PublishTransactionAsync(Transactions transaction);
        #endregion
    }
}