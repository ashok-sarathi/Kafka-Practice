using Confluent.Kafka;

namespace KafkaPractice.Producer
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var config = new ProducerConfig
            {
                BootstrapServers = "localhost:9092"
            };

            using var producer = new ProducerBuilder<Null, string>(config).Build();

            try
            {
                var result = producer.ProduceAsync(
                    "my-topic",
                    new Message<Null, string> { Value = "Hello Kafka from .NET!" }
                ).GetAwaiter().GetResult();

                Console.WriteLine($"Delivered to {result.TopicPartitionOffset}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }
    }
}
