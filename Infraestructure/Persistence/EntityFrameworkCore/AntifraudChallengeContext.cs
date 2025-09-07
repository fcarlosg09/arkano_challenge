#region Usings
using Domain.Entities;
using Infraestructure.Persistence.EntityFrameworkCore.Configs;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
#endregion

namespace Infraestructure.Persistence.EntityFrameworkCore
{
	public class AntifraudChallengeContext : DbContext
    {
        #region Constructor
        public AntifraudChallengeContext(DbContextOptions options) : base(options)
        {
            AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);
        }
        #endregion

        #region Métodos
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);
            AppContext.SetSwitch("Npgsql.DisableDateTimeInfinityConversions", true);

            #region Configs
            modelBuilder.ApplyConfiguration(new TransactionsConfig());
            #endregion
        }
        #endregion

        #region DbSets
        public DbSet<Transactions>? Transactions { get; set; }
        #endregion
    }
}