using System;
using Volo.Abp;

namespace nApps.Futs.Stations;

public class StationImage
{
    public string BlobName { get; set; } = string.Empty;

    public string FileName { get; set; } = string.Empty;

    public string ContentType { get; set; } = string.Empty;

    public StationImage()
    {
    }

    public StationImage(string blobName, string fileName, string contentType)
    {
        BlobName = Check.NotNullOrWhiteSpace(blobName, nameof(blobName));
        var validatedFileName = Check.NotNullOrWhiteSpace(fileName, nameof(fileName));
        var validatedContentType = Check.NotNullOrWhiteSpace(contentType, nameof(contentType));

        if (validatedFileName.Length > StationConsts.MaxImageFileNameLength)
        {
            throw new ArgumentException($"File name cannot be longer than {StationConsts.MaxImageFileNameLength} characters.", nameof(fileName));
        }

        if (validatedContentType.Length > StationConsts.MaxImageContentTypeLength)
        {
            throw new ArgumentException($"Content type cannot be longer than {StationConsts.MaxImageContentTypeLength} characters.", nameof(contentType));
        }

        FileName = validatedFileName;
        ContentType = validatedContentType;
    }
}
