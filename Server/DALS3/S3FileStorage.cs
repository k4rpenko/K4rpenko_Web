using Amazon.S3;
using Amazon.S3.Model;
using Core.Models;
using Core.S3;
using Microsoft.Extensions.Options;

namespace DALMinio;

public class S3FileStorage : IFileStorage
{
    private readonly IAmazonS3 _s3;
    private readonly S3Options _options;

    public S3FileStorage(
        IAmazonS3 s3,
        IOptions<S3Options> options)
    {
        _s3 = s3;
        _options = options.Value;
    }
    
    public async Task<string> UploadAsync(Stream stream, string fileName, string contentType, CancellationToken cancellationToken = default)
    {
        var extension = Path.GetExtension(fileName);
        
        var key = $"images/{Guid.NewGuid()}{extension}";

        var req = new PutObjectRequest
        {
            BucketName = _options.BucketName,
            Key = key,
            InputStream = stream,
            ContentType = contentType
        };
        
        await _s3.PutObjectAsync(req, cancellationToken);
        
        var url =
            $"{_options.PublicUrl.TrimEnd('/')}/" +
            $"{_options.BucketName}/" +
            $"{key}";

        return url;
    }

    public async Task<Stream> GetAsync(string key, CancellationToken cancellationToken = default)
    {
        var res = await _s3.GetObjectAsync(_options.BucketName, key, cancellationToken);
        
        var stream = new MemoryStream();
        
        await res.ResponseStream.CopyToAsync(stream, cancellationToken);
        
        stream.Position = 0;
        
        return stream;
    }

    public async Task<bool> DeleteAsync(string keyOrUrl, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(keyOrUrl))
            return false;
        
        var key = keyOrUrl;
        
        if (Uri.TryCreate(keyOrUrl, UriKind.Absolute, out var uri))
        {
            var path = uri.AbsolutePath.TrimStart('/');

            var bucketPrefix = $"{_options.BucketName}/";

            if (path.StartsWith(
                    bucketPrefix,
                    StringComparison.OrdinalIgnoreCase))
            {
                key = path[bucketPrefix.Length..];
            }
        }

        await _s3.DeleteObjectAsync(
            _options.BucketName,
            key,
            cancellationToken);

        return true;
    }
}