#region Usings
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
#endregion

namespace Infraestructure.Persistence.EntityFrameworkCore.Configs
{
    public class TransactionsConfig : IEntityTypeConfiguration<Transactions>
    {
        #region Configure
        public void Configure(EntityTypeBuilder<Transactions> builder)
        {
            builder.ToTable("tbtransactions");
            builder.HasKey(x => x.TransactionExternalId);
        }
        #endregion
    }
}