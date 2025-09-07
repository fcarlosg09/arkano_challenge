#region Usings
using Domain.Tables;
#endregion

namespace Domain.Dtos
{
	public class TransactionsDto : TableTransactions
    {
        #region Other properties
        public string? TransferTypeName { get; set; }
        #endregion
    }
}