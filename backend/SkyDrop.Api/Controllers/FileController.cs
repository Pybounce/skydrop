
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Microsoft.AspNetCore.Mvc;
using Skydrop.Events;
using SkyDrop.Api.Data;
using SkyDrop.Api.ServiceInterfaces;

namespace SkyDrop.Api.Controllers;

[ApiController]
[Route("[controller]")]
public class FileController: ControllerBase
{
    private readonly IFileUploader _fileUploader;
    private readonly IFileDownloader _fileDownloader;
    private readonly IFileMetadataDb _metadataDb;
    private readonly IEventService _eventService;

    public FileController(IFileUploader fileUploader, IFileDownloader fileDownloader, IFileMetadataDb metadataDb, IEventService eventService)
    {
        _fileUploader = fileUploader;
        _fileDownloader = fileDownloader;
        _metadataDb = metadataDb;
        _eventService = eventService;
    }

    [HttpPost(Name = "Upload")]
    [RequestSizeLimit(5L * 1024 * 1024 * 1024)]
    public async Task<IActionResult> Upload(CancellationToken ct)
    {
        var startedAt = DateTimeOffset.UtcNow;
        var timer = Stopwatch.StartNew();

        if (Request.ContentLength == null) { return StatusCode(StatusCodes.Status411LengthRequired); }
        var size = Request.ContentLength.Value;
        var name = GetFileName();
        var content = Request.Body;

        var uploadResult = await _fileUploader.Upload(content, name, size, ct);
        
        switch (uploadResult)
        {
            case UploadResult.Success r:
            {
                await _eventService.PublishAsync(
                    FileEventTypes.Source,
                    FileEventTypes.Uploaded,
                    new FileUploaded
                    {
                        FileId = r.FileId,
                        Bytes = size,
                        StartedAt = startedAt,
                        DurationMs = timer.ElapsedMilliseconds,
                        ContentType = null,
                        ClientCountry = null,
                    },
                    subject: $"files/{r.FileId}"
                );

                return Ok(r.FileId);
            }
            case UploadResult.UsageLimitReached:
                return Problem(null, null, StatusCodes.Status429TooManyRequests, "Update quota reached.", null);
            default:
                throw new UnreachableException();
        }
    }

    [HttpGet("Download/{key}", Name = nameof(Download))]
    public async Task<IActionResult> Download(string key, CancellationToken ct)
    {
        var startedAt = DateTimeOffset.UtcNow;
        var timer = Stopwatch.StartNew();

        var downloadResult = await _fileDownloader.Download(key, ct);

        Response.Headers["X-Content-Type-Options"] = "nosniff";

        switch (downloadResult)
        {
            case DownloadResult.Success r:
            {
                await _eventService.PublishAsync(
                    FileEventTypes.Source,
                    FileEventTypes.Downloaded,
                    new FileDownloaded
                    {
                        FileId = key,
                        StartedAt = startedAt,
                        DurationMs = timer.ElapsedMilliseconds,
                        ClientCountry = null
                    },
                    subject: $"files/{key}"
                );
                return File(r.Content, "application/octet-stream", r.Metadata.Name, enableRangeProcessing: true);
            }
            case DownloadResult.UsageLimitReached:
                return Problem(null, null, StatusCodes.Status429TooManyRequests, "Download quota reached.", null);
            default:
                throw new UnreachableException();
        }
    }

    [HttpGet("Metadata/{key}", Name = nameof(Metadata))]
    public async Task<IActionResult> Metadata(string key, CancellationToken ct)
    {
        var metadata = await _metadataDb.ReadAsync(key, ct);
        if (metadata == null) { return NotFound(); }
        return Ok(metadata);
    }

    private string GetFileName()
    {
        var raw = Request.Headers["X-File-Name"].ToString();
        var name = string.IsNullOrWhiteSpace(raw) ? "file" : Uri.UnescapeDataString(raw);
        name = Path.GetFileName(name);
        if (name.Length > 200) { name = name[..200]; }
        return string.IsNullOrWhiteSpace(name) ? "file" : name;
    }

}