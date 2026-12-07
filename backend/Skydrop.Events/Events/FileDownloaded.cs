
namespace Skydrop.Events;

public record FileDownloaded
{
    public required string FileId { get; init; }
    public required DateTimeOffset StartedAt { get; init; }
    public required long DurationMs { get; init; }
    public string? ClientCountry { get; init; }
}