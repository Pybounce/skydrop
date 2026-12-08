
using Microsoft.Extensions.Logging;
using System.Text.Json;
using Azure.Messaging;
using Microsoft.Azure.Functions.Worker;
using Skydrop.Events;

namespace Skydrop.Analytics.Functions;

public class FileFunctions(ILogger<FileFunctions> logger)
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);
    
    [Function(nameof(HandleFileUploads))]
    public Task HandleFileUploads([EventGridTrigger] CloudEvent e)
    {
        var data = e.Data?.ToObjectFromJson<FileUploaded>(Json) ?? throw new InvalidOperationException($"Event {e.Id} failed to convert to FileUploaded");
        logger.LogInformation("Uploaded file with id {file}", data.FileId);
        // store
        return Task.CompletedTask;
    }

    [Function(nameof(HandleFileDownloads))]
    public Task HandleFileDownloads([EventGridTrigger] CloudEvent e)
    {
        var data = e.Data?.ToObjectFromJson<FileDownloaded>(Json) ?? throw new InvalidOperationException($"Event {e.Id} failed to convert to FileDownloaded");
        logger.LogInformation("Downloaded file with id {fileId}", data.FileId);
        // store
        return Task.CompletedTask;
    }
}