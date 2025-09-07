using System;
namespace Domain.Models
{
	public class TransactionCreateModel
	{
        #region Properties
        public Guid SourceAccountId { get; set; }
        public Guid TargetAccountId { get; set; }
        public int TransferTypeId { get; set; }
        public decimal Value { get; set; }
        #endregion
    }
}