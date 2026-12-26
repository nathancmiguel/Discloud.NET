using System.Text.Json;
using System.Text.Json.Serialization;

namespace Discloud.DTOs;

/// <summary>The CDN add-on and its quota (<c>GET /cdn/usage</c>).</summary>
public sealed record CdnUsage : DiscloudResponse
{
    /// <summary>Whether the account has an active <c>cdn</c> add-on.</summary>
    [JsonPropertyName("hasAddon")]
    public bool? HasAddon { get; init; }

    /// <summary>The quota in gigabytes.</summary>
    [JsonPropertyName("quotaGb")]
    public double? QuotaGb { get; init; }

    /// <summary>The quota in bytes.</summary>
    [JsonPropertyName("quotaBytes")]
    public long? QuotaBytes { get; init; }

    /// <summary>The bytes in use.</summary>
    [JsonPropertyName("usedBytes")]
    public long? UsedBytes { get; init; }

    /// <summary>The bytes still available.</summary>
    [JsonPropertyName("remainingBytes")]
    public long? RemainingBytes { get; init; }

    /// <summary>The used space, formatted for display.</summary>
    [JsonPropertyName("usedHuman")]
    public string? UsedHuman { get; init; }

    /// <summary>The quota, formatted for display.</summary>
    [JsonPropertyName("quotaHuman")]
    public string? QuotaHuman { get; init; }
}

/// <summary>A file in a CDN listing.</summary>
public sealed record CdnFile
{
    /// <summary>The path, relative to the root of your CDN.</summary>
    [JsonPropertyName("path")]
    public string? Path { get; init; }

    /// <summary>The size in bytes.</summary>
    [JsonPropertyName("size")]
    public long? Size { get; init; }

    /// <summary>The public URL, downloadable without a token.</summary>
    [JsonPropertyName("url")]
    public string? Url { get; init; }
}

/// <summary>A folder in a CDN listing.</summary>
public sealed record CdnFolder
{
    /// <summary>The path, relative to the root of your CDN.</summary>
    [JsonPropertyName("path")]
    public string? Path { get; init; }
}

/// <summary>The files and folders under a prefix (<c>GET /cdn/list</c>).</summary>
public sealed record CdnListResponse : DiscloudResponse
{
    /// <summary>The listed folder prefix.</summary>
    [JsonPropertyName("prefix")]
    public string? Prefix { get; init; }

    /// <summary>The files under the prefix.</summary>
    [JsonPropertyName("files")]
    public IReadOnlyList<CdnFile>? Files { get; init; }

    /// <summary>The folders under the prefix.</summary>
    [JsonPropertyName("folders")]
    public IReadOnlyList<CdnFolder>? Folders { get; init; }

    /// <summary>
    /// Properties the API contract does not document, such as the token of the next page. <see langword="null"/>
    /// when there are none.
    /// </summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalData { get; set; }
}

/// <summary>The metadata of a CDN file (<c>GET /cdn/file</c>).</summary>
public sealed record CdnFileResponse : DiscloudResponse
{
    /// <summary>Whether the file exists.</summary>
    [JsonPropertyName("exists")]
    public bool? Exists { get; init; }

    /// <summary>The path, relative to the root of your CDN.</summary>
    [JsonPropertyName("path")]
    public string? Path { get; init; }

    /// <summary>The size in bytes.</summary>
    [JsonPropertyName("size")]
    public long? Size { get; init; }

    /// <summary>The MIME type.</summary>
    [JsonPropertyName("contentType")]
    public string? ContentType { get; init; }

    /// <summary>The public URL, downloadable without a token.</summary>
    [JsonPropertyName("url")]
    public string? Url { get; init; }
}

/// <summary>The result of deleting a CDN file.</summary>
public sealed record CdnDeleteFileResponse : DiscloudResponse
{
    /// <summary>Whether the file was deleted.</summary>
    [JsonPropertyName("deleted")]
    public bool? Deleted { get; init; }

    /// <summary>The number of bytes released from the quota.</summary>
    [JsonPropertyName("freedBytes")]
    public long? FreedBytes { get; init; }
}

/// <summary>The result of a simple upload (<c>PUT /cdn/upload</c>).</summary>
public sealed record CdnUploadResponse : DiscloudResponse
{
    /// <summary>The storage key of the file.</summary>
    [JsonPropertyName("key")]
    public string? Key { get; init; }

    /// <summary>The public URL, downloadable without a token.</summary>
    [JsonPropertyName("url")]
    public string? Url { get; init; }

    /// <summary>The size in bytes.</summary>
    [JsonPropertyName("size")]
    public long? Size { get; init; }

    /// <summary>The MIME type.</summary>
    [JsonPropertyName("contentType")]
    public string? ContentType { get; init; }
}

/// <summary>The body of <c>POST /cdn/folder</c>.</summary>
internal sealed record CdnFolderRequest
{
    /// <summary>The folder path.</summary>
    [JsonPropertyName("path")]
    public required string Path { get; init; }
}

/// <summary>The result of creating a folder.</summary>
public sealed record CdnFolderResponse : DiscloudResponse
{
    /// <summary>The path, relative to the root of your CDN.</summary>
    [JsonPropertyName("path")]
    public string? Path { get; init; }
}

/// <summary>The result of deleting a folder.</summary>
public sealed record CdnDeleteFolderResponse : DiscloudResponse
{
    /// <summary>The number of objects deleted.</summary>
    [JsonPropertyName("deletedCount")]
    public int? DeletedCount { get; init; }

    /// <summary>The number of bytes released from the quota.</summary>
    [JsonPropertyName("freedBytes")]
    public long? FreedBytes { get; init; }
}

/// <summary>Describes a large file to be uploaded in parts (<c>POST /cdn/multipart</c>).</summary>
public sealed record CdnMultipartUploadRequest
{
    /// <summary>The destination path, relative to the root of your CDN.</summary>
    [JsonPropertyName("path")]
    public required string Path { get; init; }

    /// <summary>The total file size in bytes.</summary>
    [JsonPropertyName("size")]
    public required long Size { get; init; }

    /// <summary>The MIME type of the file.</summary>
    [JsonPropertyName("contentType")]
    public string? ContentType { get; init; }

    /// <summary>Whether to overwrite an existing file. The API default is <see langword="true"/>.</summary>
    [JsonPropertyName("upsert")]
    public bool? Upsert { get; init; }
}

/// <summary>A started multipart upload.</summary>
public sealed record CdnMultipartUploadResponse : DiscloudResponse
{
    /// <summary>The identifier used to send the parts and complete the upload.</summary>
    [JsonPropertyName("uploadId")]
    public string? UploadId { get; init; }

    /// <summary>The path, relative to the root of your CDN.</summary>
    [JsonPropertyName("path")]
    public string? Path { get; init; }

    /// <summary>The size in bytes.</summary>
    [JsonPropertyName("size")]
    public long? Size { get; init; }

    /// <summary>The suggested size of each part, in bytes.</summary>
    [JsonPropertyName("partSizeHint")]
    public long? PartSizeHint { get; init; }
}

/// <summary>A part listed when completing a multipart upload.</summary>
public sealed record CdnPart
{
    /// <summary>The part number, starting at 1.</summary>
    [JsonPropertyName("partNumber")]
    public required int PartNumber { get; init; }

    /// <summary>The entity tag returned when the part was uploaded.</summary>
    [JsonPropertyName("etag")]
    public required string ETag { get; init; }
}

/// <summary>An uploaded part.</summary>
public sealed record CdnPartResponse : DiscloudResponse
{
    /// <summary>The part number.</summary>
    [JsonPropertyName("partNumber")]
    public int? PartNumber { get; init; }

    /// <summary>The entity tag of the part.</summary>
    [JsonPropertyName("etag")]
    public string? ETag { get; init; }

    /// <summary>The size in bytes.</summary>
    [JsonPropertyName("size")]
    public long? Size { get; init; }
}

/// <summary>The body of the multipart completion.</summary>
internal sealed record CdnCompleteMultipartRequest
{
    /// <summary>The uploaded parts.</summary>
    [JsonPropertyName("parts")]
    public required IReadOnlyList<CdnPart> Parts { get; init; }
}

/// <summary>A completed multipart upload.</summary>
public sealed record CdnCompleteMultipartResponse : DiscloudResponse
{
    /// <summary>The path, relative to the root of your CDN.</summary>
    [JsonPropertyName("path")]
    public string? Path { get; init; }

    /// <summary>The public URL, downloadable without a token.</summary>
    [JsonPropertyName("url")]
    public string? Url { get; init; }

    /// <summary>The size in bytes.</summary>
    [JsonPropertyName("size")]
    public long? Size { get; init; }
}
