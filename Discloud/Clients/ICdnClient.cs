using Discloud.DTOs;

namespace Discloud.Clients;

/// <summary>
/// Manages the files of the CDN add-on (<c>/cdn</c>). Available through <see cref="IDiscloudClient.Cdn"/>.
/// </summary>
/// <remarks>
/// Paths are relative to the root of your CDN: no user ID and no leading slash. Large uploads can exceed
/// <c>DiscloudClientOptions.Timeout</c>, so raise it when needed.
/// </remarks>
public interface ICdnClient
{
    /// <summary>Gets the usage and quota of the CDN add-on (<c>GET /cdn/usage</c>).</summary>
    /// <param name="cancellationToken">A token to cancel the request.</param>
    /// <returns>The usage and quota.</returns>
    /// <exception cref="DiscloudApiException">The API rejected the request.</exception>
    /// <exception cref="DiscloudException">The API could not be reached or returned an invalid response.</exception>
    Task<CdnUsage> GetUsageAsync(CancellationToken cancellationToken = default);

    /// <summary>Lists files and folders (<c>GET /cdn/list</c>).</summary>
    /// <param name="prefix">Relative folder prefix such as <c>images/</c>, without a leading slash.</param>
    /// <param name="maxKeys">The page size.</param>
    /// <param name="continuationToken">The token of the page to read.</param>
    /// <param name="cancellationToken">A token to cancel the request.</param>
    /// <returns>The listing.</returns>
    /// <exception cref="DiscloudApiException">The API rejected the request.</exception>
    /// <exception cref="DiscloudException">The API could not be reached or returned an invalid response.</exception>
    Task<CdnListResponse> ListAsync(string? prefix = null, int? maxKeys = null, string? continuationToken = null, CancellationToken cancellationToken = default);

    /// <summary>Gets the metadata of a file (<c>GET /cdn/file</c>).</summary>
    /// <param name="path">Relative file path.</param>
    /// <param name="cancellationToken">A token to cancel the request.</param>
    /// <returns>The metadata.</returns>
    /// <exception cref="ArgumentException"><paramref name="path"/> is null, empty or whitespace.</exception>
    /// <exception cref="DiscloudNotFoundException">The file does not exist.</exception>
    /// <exception cref="DiscloudApiException">The API rejected the request.</exception>
    /// <exception cref="DiscloudException">The API could not be reached or returned an invalid response.</exception>
    Task<CdnFileResponse> GetFileAsync(string path, CancellationToken cancellationToken = default);

    /// <summary>Deletes a file (<c>DELETE /cdn/file</c>).</summary>
    /// <param name="path">Relative file path.</param>
    /// <param name="cancellationToken">A token to cancel the request.</param>
    /// <returns>The result.</returns>
    /// <exception cref="ArgumentException"><paramref name="path"/> is null, empty or whitespace.</exception>
    /// <exception cref="DiscloudNotFoundException">The file does not exist.</exception>
    /// <exception cref="DiscloudApiException">The API rejected the request.</exception>
    /// <exception cref="DiscloudException">The API could not be reached or returned an invalid response.</exception>
    Task<CdnDeleteFileResponse> DeleteFileAsync(string path, CancellationToken cancellationToken = default);

    /// <summary>Uploads a file of up to about 100 MB (<c>PUT /cdn/upload</c>). Use multipart upload for larger files.</summary>
    /// <param name="path">Relative destination path.</param>
    /// <param name="content">The file bytes, read from the current position. The stream is not disposed.</param>
    /// <param name="size">The exact number of bytes. Required only when the stream cannot seek.</param>
    /// <param name="upsert">Whether to overwrite an existing file. The API default is <see langword="true"/>.</param>
    /// <param name="contentType">The MIME type. Defaults to <c>application/octet-stream</c>.</param>
    /// <param name="cancellationToken">A token to cancel the request.</param>
    /// <returns>The uploaded file.</returns>
    /// <exception cref="ArgumentException"><paramref name="path"/> is null, empty or whitespace.</exception>
    /// <exception cref="ArgumentException">The stream is not readable, or it cannot seek and no size was given.</exception>
    /// <exception cref="DiscloudForbiddenException">The account has no active CDN add-on.</exception>
    /// <exception cref="DiscloudApiException">The API rejected the request.</exception>
    /// <exception cref="DiscloudException">The API could not be reached or returned an invalid response.</exception>
    Task<CdnUploadResponse> UploadAsync(string path, Stream content, long? size = null, bool? upsert = null, string? contentType = null, CancellationToken cancellationToken = default);

    /// <summary>Creates an empty folder (<c>POST /cdn/folder</c>).</summary>
    /// <param name="path">Relative folder path.</param>
    /// <param name="cancellationToken">A token to cancel the request.</param>
    /// <returns>The created folder.</returns>
    /// <exception cref="ArgumentException"><paramref name="path"/> is null, empty or whitespace.</exception>
    /// <exception cref="DiscloudForbiddenException">The account has no active CDN add-on.</exception>
    /// <exception cref="DiscloudApiException">The API rejected the request.</exception>
    /// <exception cref="DiscloudException">The API could not be reached or returned an invalid response.</exception>
    Task<CdnFolderResponse> CreateFolderAsync(string path, CancellationToken cancellationToken = default);

    /// <summary>Deletes every object under a prefix (<c>DELETE /cdn/folder</c>).</summary>
    /// <param name="prefix">Relative folder prefix.</param>
    /// <param name="cancellationToken">A token to cancel the request.</param>
    /// <returns>The result.</returns>
    /// <exception cref="ArgumentException"><paramref name="prefix"/> is null, empty or whitespace.</exception>
    /// <exception cref="DiscloudApiException">The API rejected the request.</exception>
    /// <exception cref="DiscloudException">The API could not be reached or returned an invalid response.</exception>
    Task<CdnDeleteFolderResponse> DeleteFolderAsync(string prefix, CancellationToken cancellationToken = default);

    /// <summary>Starts a multipart upload for files larger than about 100 MB (<c>POST /cdn/multipart</c>).</summary>
    /// <param name="request">The destination and total size.</param>
    /// <param name="cancellationToken">A token to cancel the request.</param>
    /// <returns>The upload identifier and suggested part size.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="request"/> is <see langword="null"/>.</exception>
    /// <exception cref="DiscloudForbiddenException">The account has no active CDN add-on.</exception>
    /// <exception cref="DiscloudApiException">The API rejected the request.</exception>
    /// <exception cref="DiscloudException">The API could not be reached or returned an invalid response.</exception>
    Task<CdnMultipartUploadResponse> StartMultipartUploadAsync(CdnMultipartUploadRequest request, CancellationToken cancellationToken = default);

    /// <summary>Uploads one part (<c>PUT /cdn/multipart/{uploadId}/parts/{partNumber}</c>). Every part but the last must have at least 5 MB, and each request at most about 100 MB.</summary>
    /// <param name="uploadId">The identifier returned by <c>StartMultipartUploadAsync</c>.</param>
    /// <param name="partNumber">The part number, starting at 1.</param>
    /// <param name="content">A stream holding only this part, read from the current position. It is not disposed.</param>
    /// <param name="size">The exact number of bytes. Required only when the stream cannot seek.</param>
    /// <param name="cancellationToken">A token to cancel the request.</param>
    /// <returns>The uploaded part.</returns>
    /// <exception cref="ArgumentException"><paramref name="uploadId"/> is null, empty or whitespace.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="partNumber"/> is less than 1.</exception>
    /// <exception cref="DiscloudApiException">The API rejected the request.</exception>
    /// <exception cref="DiscloudException">The API could not be reached or returned an invalid response.</exception>
    Task<CdnPartResponse> UploadPartAsync(string uploadId, int partNumber, Stream content, long? size = null, CancellationToken cancellationToken = default);

    /// <summary>Finishes a multipart upload (<c>POST /cdn/multipart/{uploadId}/complete</c>).</summary>
    /// <param name="uploadId">The upload identifier.</param>
    /// <param name="parts">The uploaded parts. When <see langword="null"/>, no body is sent.</param>
    /// <param name="cancellationToken">A token to cancel the request.</param>
    /// <returns>The completed file.</returns>
    /// <exception cref="ArgumentException"><paramref name="uploadId"/> is null, empty or whitespace.</exception>
    /// <exception cref="DiscloudApiException">The API rejected the request.</exception>
    /// <exception cref="DiscloudException">The API could not be reached or returned an invalid response.</exception>
    Task<CdnCompleteMultipartResponse> CompleteMultipartUploadAsync(string uploadId, IEnumerable<CdnPart>? parts = null, CancellationToken cancellationToken = default);
}
