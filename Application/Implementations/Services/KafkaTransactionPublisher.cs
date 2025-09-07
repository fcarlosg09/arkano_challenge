#region Usings
using Confluent.Kafka;
using Domain.Entities;
using System.Text.Json;
using Domain.Interfaces.Services.Kafka;
using Infraestructure.Messaging;
using Microsoft.Extensions.Options;
#endregion

namespace Application.Implementations.Services
{
	public class KafkaTransactionPublisher : ITransactionPublisher
	{
        private readonly KafkaSettings _settings;

        public KafkaTransactionPublisher(IOptions<KafkaSettings> settings)
        {
            _settings = settings.Value;
        }

        public async Task PublishTransactionAsync(Transactions transaction)
        {
            var config = new ProducerConfig { BootstrapServers = _settings.BootstrapServers };

            using var producer = new ProducerBuilder<string, string>(config).Build();
            var message = new Message<string, string>
            {
                Key = transaction.TransactionExternalId.ToString(),
                Value = JsonSerializer.Serialize(transaction)
            };
            await producer.ProduceAsync(_settings.TopicPending, message);
        }
    }
}