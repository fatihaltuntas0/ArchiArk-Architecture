using Amazon.S3;
using Amazon.S3.Model;
using ArchiArk.Business.Base;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using System.Net;

namespace ArchiArk.Business.Services.FileServices
{
    public class FileService(IAmazonS3 s3client, IConfiguration configuration) : IFileService
    {
        private readonly string bucketName = configuration["AWS:BucketName"];

        public async Task<BaseResult<object>> DeleteFileAsync(string imageUrl)
        {
            if (string.IsNullOrWhiteSpace(imageUrl) || !Uri.TryCreate(imageUrl, UriKind.Absolute, out var uri))
            {
                return BaseResult<object>.Fail("A valid image URL is required.");
            }

            var fileKey = Uri.UnescapeDataString(uri.AbsolutePath).TrimStart('/');
            var request = new DeleteObjectRequest
            {
                BucketName = bucketName,
                Key = fileKey
            };

            var response = await s3client.DeleteObjectAsync(request);

            if(response.HttpStatusCode == HttpStatusCode.NoContent)
            {
                return BaseResult<object>.Success();
            }

            return BaseResult<object>.Fail("Delete Failed.");
        }

        public async Task<BaseResult<object>> UploadImageToS3Async(IFormFile? file)
        {
            if(file is null || file.Length is 0)
            {
                return BaseResult<object>.Fail("File is required.");
            }

            await s3client.EnsureBucketExistsAsync(bucketName);
            var key = $"{Guid.NewGuid()}-{file.FileName}";

            var request = new PutObjectRequest
            {
                BucketName = bucketName,
                Key = key,
                InputStream = file.OpenReadStream(),
                CannedACL = S3CannedACL.PublicRead
            };

            request.Metadata.Add("Content-Type", file.ContentType);

            await s3client.PutObjectAsync(request);

            string fileUrl = $"https://{bucketName}.s3.{s3client.Config.RegionEndpoint.SystemName}.amazonaws.com/{key}";

            return BaseResult<object>.Success(new { imageUrl = fileUrl });
        }
    }
}
