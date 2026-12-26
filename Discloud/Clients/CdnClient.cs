using System.Globalization;
using System.Net.Http.Headers;
using Discloud.DTOs;
using Discloud.Http;

namespace Discloud.Clients;

internal sealed class CdnClient(DiscloudConnection connection) : ICdnClient
{
    private static readonly DiscloudJsonContext Json = DiscloudJsonContext.Default;

    public Task<CdnUsage> GetUsageAsync(CancellationToken cancellationToken = default)
        => connection.SendAsync(HttpMethod.Get, "cdn/usage", Json.CdnUsage, cancellationToken);

    public Task<CdnListResponse> ListAsync(string? prefix = null, int? maxKeys = null, string? continuationToken = null, CancellationToken cancellationToken = default)
    {
        var path = ApiPath.WithQuery(
            "cdn/list",
            ("prefix", prefix),
            ("maxKeys", maxKeys?.ToString(CultureInfo.InvariantCulture)),
            ("continuationToken", continuationToken));
        return connection.SendAsync(HttpMethod.Get, path, Json.CdnListResponse, cancellationToken);
    }

    public Task<CdnFileResponse> GetFileAsync(string path, CancellationToken cancellationToken = default)
        => connection.SendAsync(HttpMethod.Get, FilePath(path), Json.CdnFileResponse, cancellationToken);

    public Task<CdnDeleteFileResponse> DeleteFileAsync(string path, CancellationToken cancellationToken = default)
        => connection.SendAsync(HttpMethod.Delete, FilePath(path), Json.CdnDeleteFileResponse, cancellationToken);

    public Task<CdnUploadResponse> UploadAsync(string path, Stream content, long? size = null, bool? upsert = null, string? contentType = null, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);
        var length = ContentLength(content, size);
        var route = ApiPath.WithQuery(
            "cdn/upload",
            ("path", path),
            ("size", length.ToString(CultureInfo.InvariantCulture)),
            ("upsert", upsert is { } value ? (value ? "true" : "false") : null));
        var body = CreateFileContent(content, path[(path.LastIndexOf('/') + 1)..], contentType);
        return connection.SendAsync(HttpMethod.Put, route, body, Json.CdnUploadResponse, cancellationToken);
    }

    public Task<CdnFolderResponse> CreateFolderAsync(string path, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);
        return connection.SendJsonAsync(
            HttpMethod.Post, "cdn/folder", new CdnFolderRequest { Path = path }, Json.CdnFolderRequest, Json.CdnFolderResponse, cancellationToken);
    }

    public Task<CdnDeleteFolderResponse> DeleteFolderAsync(string prefix, CancellationToken cancellationToken = default)
    {
        // A blank prefix could match every object, so it is rejected before any request.
        ArgumentException.ThrowIfNullOrWhiteSpace(prefix);
        var route = ApiPath.WithQuery("cdn/folder", ("prefix", prefix));
        return connection.SendAsync(HttpMethod.Delete, route, Json.CdnDeleteFolderResponse, cancellationToken);
    }

    public Task<CdnMultipartUploadResponse> StartMultipartUploadAsync(CdnMultipartUploadRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        return connection.SendJsonAsync(
            HttpMethod.Post, "cdn/multipart", request, Json.CdnMultipartUploadRequest, Json.CdnMultipartUploadResponse, cancellationToken);
    }

    public Task<CdnPartResponse> UploadPartAsync(string uploadId, int partNumber, Stream content, long? size = null, CancellationToken cancellationToken = default)
    {
        var upload = UploadPath(uploadId);
        ArgumentOutOfRangeException.ThrowIfLessThan(partNumber, 1);
        var length = ContentLength(content, size);
        var number = partNumber.ToString(CultureInfo.InvariantCulture);
        var route = ApiPath.WithQuery($"{upload}/parts/{number}", ("size", length.ToString(CultureInfo.InvariantCulture)));
        var body = CreateFileContent(content, $"part-{number}", contentType: null);
        return connection.SendAsync(HttpMethod.Put, route, body, Json.CdnPartResponse, cancellationToken);
    }

    public Task<CdnCompleteMultipartResponse> CompleteMultipartUploadAsync(string uploadId, IEnumerable<CdnPart>? parts = null, CancellationToken cancellationToken = default)
    {
        var route = UploadPath(uploadId) + "/complete";
        var body = parts is null
            ? null
            : DiscloudConnection.CreateJsonContent(new CdnCompleteMultipartRequest { Parts = [.. parts] }, Json.CdnCompleteMultipartRequest);
        return connection.SendAsync(HttpMethod.Post, route, body, Json.CdnCompleteMultipartResponse, cancellationToken);
    }

    private static string FilePath(string path)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);
        return ApiPath.WithQuery("cdn/file", ("path", path));
    }

    private static string UploadPath(string uploadId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(uploadId);
        return $"cdn/multipart/{ApiPath.Segment(uploadId)}";
    }

    private static long ContentLength(Stream content, long? size)
    {
        ArgumentNullException.ThrowIfNull(content);
        if (!content.CanRead)
        {
            throw new ArgumentException("The stream must be readable.", nameof(content));
        }

        var length = size ?? (content.CanSeek
            ? content.Length - content.Position
            : throw new ArgumentException("A size is required when the stream cannot seek.", nameof(size)));
        ArgumentOutOfRangeException.ThrowIfNegative(length, nameof(size));
        return length;
    }

    private static MultipartFormDataContent CreateFileContent(Stream content, string fileName, string? contentType)
    {
        // Parse first, so an invalid MIME type fails before any content object is created.
        var mediaType = MediaTypeHeaderValue.Parse(contentType ?? "application/octet-stream");
        var file = new NonOwningStreamContent(content);
        file.Headers.ContentType = mediaType;
        return new MultipartFormDataContent { { file, "file", string.IsNullOrWhiteSpace(fileName) ? "file" : fileName } };
    }
}
