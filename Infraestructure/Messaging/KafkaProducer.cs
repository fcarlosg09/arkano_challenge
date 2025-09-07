#region Usings
using System.Text.Json;
using Confluent.Kafka;
using Domain.Dtos;
using Microsoft.Extensions.Options;
#endregion

namespace Infraestructure.Messaging
{
	public class KafkaProducer
    {
        #region Dependencies
        private readonly KafkaSettings _kafkaSettings;
        #endregion

        #region Builder
        public KafkaProducer(IOptions<KafkaSettings> kafkaOptions)
        {
            _kafkaSettings = kafkaOptions.Value;
        }
        #endregion

        #region Methods
        public async Task PublishTransactionAsync(TransactionsDto transaction)
        {
            var config = new ProducerConfig
            {
                BootstrapServers = _kafkaSettings.BootstrapServers
            };

            using var producer = new ProducerBuilder<string, string>(config).Build();
            var message = new Message<string, string>
            {
                Key = transaction.TransactionExternalId.ToString(),
                Value = JsonSerializer.Serialize(transaction)
            };

            await producer.ProduceAsync("transactions-pending", message);
        }
        #endregion
    }
}