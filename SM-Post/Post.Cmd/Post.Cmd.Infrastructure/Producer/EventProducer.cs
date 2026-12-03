using System;
using Confluent.Kafka;
using CQRS.Core.Producers;
using Microsoft.Extensions.Options;

namespace Post.Cmd.Infrastructure.Producer;

public class EventProducer : IEventProducer
{
    private readonly ProducerConfig _config;

    public EventProducer(IOptions<ProducerConfig> config)
    {
        _config = config.Value;
    }

    public async Task ProduceAsync<T>(string topic, T @event) where T : CQRS.Core.Events.BaseEvent
    {
        using var producer = new ProducerBuilder<string, string>(_config)
        .SetKeySerializer(Serializers.Utf8)
        .SetValueSerializer(Serializers.Utf8)
        .Build();

        var eventMessage = new Message<string, string>
        {
            Key = @event.Id.ToString(),
            Value = System.Text.Json.JsonSerializer.Serialize(@event, @event.GetType())
        };
        var deliveryResult = await producer.ProduceAsync(topic, eventMessage);

        if (deliveryResult.Status == PersistenceStatus.NotPersisted)
        {
            throw new Exception($"Failed to deliver message: {deliveryResult.Status}");
        }
    }
}
