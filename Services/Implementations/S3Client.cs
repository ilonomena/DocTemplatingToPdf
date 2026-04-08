using Amazon.S3.Model;
using Amazon.S3;
using DocTemplatingAndConversion.Services.Interfaces;
using System.Net;
using Amazon.Runtime;
using Amazon;
using System;

namespace DocTemplatingAndConversion.Services.Implementations
{
    public class S3Client : IS3Client
    {
        private const string serviceUrl = "http://cellar-c2.services.clever-cloud.com/";
        private const string accessKeyID = "TI94L3SUGHRGWG3UVCAM";
        private const string secretAccessKeyID = "rLgGjH2aWBKOvNkTUL9MqXlY8SiaybUM7LVdnOFL";
        private const string bucketName = "sapanet-dev";


        BasicAWSCredentials creds = new BasicAWSCredentials(accessKeyID, secretAccessKeyID);
        AmazonS3Config config = new AmazonS3Config
        {
            RegionEndpoint = RegionEndpoint.USEast2,
            ServiceURL = serviceUrl
        };

        public async Task<byte[]> GetObjectFromBucketAsync(string objectName)
        {
            using var client = new AmazonS3Client(creds, config);
            var request = new GetObjectRequest
            {
                BucketName = bucketName,
                Key = objectName,
            };
            using MemoryStream ms = new MemoryStream();
            using GetObjectResponse response = await client.GetObjectAsync(request);
            if (!response.HttpStatusCode.Equals(HttpStatusCode.OK))
                throw new AmazonS3Exception(response.HttpStatusCode.ToString());
            response.ResponseStream.CopyTo(ms);
            return ms.ToArray();
        }

        public async Task<string> UploadFileAsync(string localPath, string s3Path)
        {
            using FileStream fileStream = new FileStream(localPath, FileMode.Open, FileAccess.Read);
            byte[] buffer = new byte[81920];
            fileStream.Read(buffer, 0, buffer.Length);

            using var client = new AmazonS3Client(creds, config);
            var request = new PutObjectRequest
            {
                BucketName = bucketName,
                Key = s3Path,
                InputStream = fileStream
            };

            var response = await client.PutObjectAsync(request);
            return response.HttpStatusCode == HttpStatusCode.OK ? s3Path : string.Empty;
        }
    }
}
