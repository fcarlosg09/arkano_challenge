namespace Infraestructure.Messaging
{
	public class KafkaSettings
	{
        #region Properties
        public string BootstrapServers { get; set; } = "localhost:9092";
        public string TopicPending { get; set; } = "transactions-pending";
        #endregion
    }
}