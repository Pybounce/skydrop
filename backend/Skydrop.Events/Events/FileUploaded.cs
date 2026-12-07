
namespace Skydrop.Events;

public record FileUploaded
{
    public required string FileId { get; init; }
    public required DateTimeOffset StartedAt { get; init; }
    public required long DurationMs { get; init; }
    public required long Bytes { get; init; }
    public required string Format { get; init; }
    public string? ClientCountry { get; init; }
}