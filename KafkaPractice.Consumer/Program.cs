using Confluent.Kafka;

namespace KafkaPractice.Consumer
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var config = new ConsumerConfig
            {
                BootstrapServers = "localhost:9092",
                GroupId = "test-group",
                AutoOffsetReset = AutoOffsetReset.Earliest
            };

            using var consumer = new ConsumerBuilder<Ignore, string>(config).Build();

            consumer.Subscribe("my-topic");

            Console.WriteLine("Listening for messages...");

            while (true)
            {
                var result = consumer.Consume();

                Console.WriteLine($"Received: {result.Message.Value}");
            }
        }
    }
}
