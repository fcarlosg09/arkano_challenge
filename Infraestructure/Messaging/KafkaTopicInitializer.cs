#region Usings
using Confluent.Kafka;
using Confluent.Kafka.Admin;
#endregion

namespace Infraestructure.Messaging
{
	public class KafkaTopicInitializer
	{
        #region Dependencies
        private readonly string _bootstrapServers;
        #endregion

        #region Builder
        public KafkaTopicInitializer(string bootstrapServers)
        {
            _bootstrapServers = bootstrapServers;
        }
        #endregion

        #region Methods
        public async Task EnsureTopicExistsAsync(string topicName)
        {
            var config = new AdminClientConfig { BootstrapServers = _bootstrapServers };

            using var adminClient = new AdminClientBuilder(config).Build();

            try
            {
                await adminClient.CreateTopicsAsync(new[]
                {
                    new TopicSpecification
                    {
                        Name = topicName,
                        NumPartitions = 1,
                        ReplicationFactor = 1
                    }
                });

                Console.WriteLine($"✅ Topic '{topicName}' creado exitosamente.");
            }
            catch (CreateTopicsException ex)
            {
                if (ex.Results[0].Error.Code == ErrorCode.TopicAlreadyExists)
                    Console.WriteLine($"ℹ️ Topic '{topicName}' ya existe.");
                else
                    Console.WriteLine($"❌ Error creando topic: {ex.Results[0].Error.Reason}");
            }
        }
        #endregion
    }
}