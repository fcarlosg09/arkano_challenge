using System;
using System.Runtime.Serialization;

namespace Utils.Enums
{
	public class GenericItems
	{
        #region Enums
        #region TransactionsStatus
        public enum TransactionsStatus
        {
            [EnumMember(Value = "Pending")]
            Pending = 1,
            [EnumMember(Value = "Approved")]
            Approved = 2,
            [EnumMember(Value = "Rejected")]
            Rejected = 3
        }
        #endregion

        #region TransferTypes
        public enum TransferTypes
        {
            [EnumMember(Value = "Debit")]
            Debit = 1,
            [EnumMember(Value = "Credit")]
            Credit = 2
        }
        #endregion
        #endregion
    }
}