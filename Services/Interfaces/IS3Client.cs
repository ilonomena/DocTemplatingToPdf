namespace DocTemplatingAndConversion.Services.Interfaces
{
    public interface IS3Client
    {
        Task<byte[]> GetObjectFromBucketAsync(string objectName);
        Task<string> UploadFileAsync(string localPath, string s3Path);
    }
}
