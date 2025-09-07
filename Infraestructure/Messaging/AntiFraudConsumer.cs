#region Usings
using Confluent.Kafka;
using Domain.Entities;
using Domain.Interfaces.Generics;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.Text.Json;
#endregion

namespace Infraestructure.Messaging
{
    public class AntiFraudConsumer : BackgroundService
    {
        private readonly KafkaSettings _kafkaSettings;
        private readonly IConsumer<Ignore, string> _consumer;
        private readonly ILogger<AntiFraudConsumer> _logger;
        private readonly IServiceScopeFactory _scopeFactory;

        public AntiFraudConsumer(IOptions<KafkaSettings> kafkaOptions, ILogger<AntiFraudConsumer> logger, IServiceScopeFactory scopeFactory)
        {
            _logger = logger;
            _kafkaSettings = kafkaOptions.Value;
            var consumerConfig = new ConsumerConfig
            {
                BootstrapServers = _kafkaSettings.BootstrapServers,
                GroupId = "InventoryConsumerGroup",
                AutoOffsetReset = AutoOffsetReset.Earliest
            };

            _consumer = new ConsumerBuilder<Ignore, string>(consumerConfig).Build();

            _scopeFactory = scopeFactory;
        }

        #region Refactor
        public void ProcessTransaction(Transactions transaction, IUnitOfWork unitOfWork)
        {
            string newStatus = transaction.Value > 2000 ? "rejected" : "approved";

            var totalToday = unitOfWork.Transactions
                .Find(t => t.CreatedAt.Date == DateTime.UtcNow.Date)
                .Sum(t => t.Value);

            if (totalToday + transaction.Value > 20000)
                newStatus = "rejected";

            var dbTransaction = unitOfWork.Transactions
                .Find(t => t.TransactionExternalId == transaction.TransactionExternalId)
                .FirstOrDefault();

            if (dbTransaction != null)
            {
                dbTransaction.Status = newStatus;
                unitOfWork.Transactions.Update(dbTransaction);
                unitOfWork.Complete();
            }
            else
            {
                _logger.LogWarning($"Transaction not found: {transaction.TransactionExternalId}");
            }
        }
        #endregion

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _consumer.Subscribe(_kafkaSettings.TopicPending);

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    _logger.LogInformation("Waiting for message...");
                    var consumeResult = _consumer.Consume(TimeSpan.FromSeconds(5));
                    _logger.LogInformation("Result");

                    var message = consumeResult?.Message?.Value;

                    if (!string.IsNullOrWhiteSpace(message))
                    {
                        using var scope = _scopeFactory.CreateScope();
                        var unitOfWork = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();

                        _logger.LogInformation($"Received message: {message}");

                        var transaction = JsonSerializer.Deserialize<Transactions>(message);
                        if (transaction == null) return;

                        ProcessTransaction(transaction, unitOfWork);
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError($"Error when consuming the message: {ex.Message}");
                }

                await Task.Delay(1000, stoppingToken);
            }

            _consumer.Close();
        }
    }
}