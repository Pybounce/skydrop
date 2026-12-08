

namespace SkyDrop.Api.ServiceInterfaces;

public interface IEventService
{
    public Task PublishAsync<T>(string source, string type, T data, string? subject = null);
}