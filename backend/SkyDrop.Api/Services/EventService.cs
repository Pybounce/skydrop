
using System.Runtime.CompilerServices;
using Azure.Messaging;
using Azure.Messaging.EventGrid;
using SkyDrop.Api.ServiceInterfaces;

namespace SkyDrop.Api.Services;

public class EventService : IEventService
{

    private readonly EventGridPublisherClient _client;
    private readonly ILogger<EventService> _logger;

    public EventService(EventGridPublisherClient client, ILogger<EventService> logger)
    {
        _client = client;
        _logger = logger;
    }

    public async Task PublishAsync<T>(string source, string type, T data, string? subject = null)
    {
        try
        {
            var evnt = new CloudEvent(source, type, data) { Subject = subject };
            await _client.SendEventAsync(evnt);
        } 
        catch (Exception e)
        {
            _logger.LogError(e, "Failed to publish {type} ({subject})", type, subject);    
        }
    }
}