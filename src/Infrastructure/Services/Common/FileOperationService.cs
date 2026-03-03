using Amazon;
using Amazon.Runtime;
using Amazon.Runtime.CredentialManagement;
using Amazon.S3;
using Amazon.S3.Model;
using Amazon.S3.Transfer;
using Amazon.S3.Util;
using App.Common.Attributes;
using App.Common.Interfaces;
using App.Common.Models;
using System;
using System.IO;

namespace Infrastructure.Services.Common
{
    [SingletonService]
    public class FileOperationService : IFileOperationService
    {
        private readonly string _RawFilesPathTemplate = "RawFiles/{0}";
        private readonly string _ProfileFilesPathTemplate = "Profile/{0}";
        private readonly string _PatientPathTemplate = "Organization{0}/Patient{1}/{2}";
        private readonly string _UserPathTemplate = "Organization{0}/User{1}/{2}";

        public string SaveRawFile(AwsS3OptionsDto s3Otions, string base64FileData)
        {
            (string uniqueFileName, byte[] binaryData) = GetFileNameWithContents(base64FileData);
            var fileKey = string.Format(_RawFilesPathTemplate, uniqueFileName);
            var result = UploadFileToS3Bucket(s3Otions, fileKey, binaryData);

            if (!result)
                return string.Empty;

            return uniqueFileName;
        }

        public FileDetailDto GetRawFile(AwsS3OptionsDto s3Otions, string uniqueFileName)
        {
            var fileKey = string.Format(_RawFilesPathTemplate, uniqueFileName);
            return GetFileDetails(s3Otions, fileKey, uniqueFileName);
        }
        public string SaveProfileFile(AwsS3OptionsDto s3Otions, string base64FileData)
        {
            (string uniqueFileName, byte[] binaryData) = GetFileNameWithContents(base64FileData);
            var fileKey = string.Format(_ProfileFilesPathTemplate, uniqueFileName);
            var result = UploadFileToS3Bucket(s3Otions, fileKey, binaryData);

            if (!result)
                return string.Empty;

            return uniqueFileName;
        }
        public FileDetailDto GetPofileFile(AwsS3OptionsDto s3Otions, string uniqueFileName)
        {
            var fileKey = string.Format(_ProfileFilesPathTemplate, uniqueFileName);
            return GetFileDetails(s3Otions, fileKey, uniqueFileName);
        }

        public string SavePatientFile(AwsS3OptionsDto s3Otions, int organizationId, int patientId, string base64FileData)
        {
            (string uniqueFileName, byte[] binaryData) = GetFileNameWithContents(base64FileData);
            var fileKey = string.Format(_PatientPathTemplate, organizationId.ToString("D4"), patientId.ToString("D6"), uniqueFileName);
            var result = UploadFileToS3Bucket(s3Otions, fileKey, binaryData);

            if (!result)
                return string.Empty;

            return uniqueFileName;
        }

        public FileDetailDto GetPatientFile(AwsS3OptionsDto s3Otions, int organizationId, int patientId, string uniqueFileName)
        {
            var fileKey = string.Format(_PatientPathTemplate, organizationId.ToString("D4"), patientId.ToString("D6"), uniqueFileName);
            return GetFileDetails(s3Otions, fileKey, uniqueFileName);
        }

        public string SaveUserFile(AwsS3OptionsDto s3Otions, int organizationId, int userId, string base64FileData)
        {
            (string uniqueFileName, byte[] binaryData) = GetFileNameWithContents(base64FileData);
            var fileKey = string.Format(_UserPathTemplate, organizationId.ToString("D4"), userId.ToString("D6"), uniqueFileName);
            var result = UploadFileToS3Bucket(s3Otions, fileKey, binaryData);

            if (!result)
                return string.Empty;

            return uniqueFileName;
        }

        public FileDetailDto GetUserFile(AwsS3OptionsDto s3Otions, int organizationId, int userId, string uniqueFileName)
        {
            var fileKey = string.Format(_UserPathTemplate, organizationId.ToString("D4"), userId.ToString("D6"), uniqueFileName);
            return GetFileDetails(s3Otions, fileKey, uniqueFileName);
        }

        private static FileDetailDto GetFileDetails(AwsS3OptionsDto s3Otions, string fileKey, string fileName)
        {
            using var client = GetAmazonS3Client(s3Otions.AccessKey, s3Otions.SecretKey, s3Otions.RegionName);

            if (!DoesFileExists(client, s3Otions.BucketName, fileKey))
                return GetSinglePixelPNGFile();

            var request = new GetObjectRequest
            {
                BucketName = s3Otions.BucketName,
                Key = fileKey
            };

            using (GetObjectResponse response = client.GetObjectAsync(request).GetAwaiter().GetResult())
            using (Stream responseStream = response.ResponseStream)
            using (var memoryStream = new MemoryStream())
            {
                string contentType = response.Headers["Content-Type"];
                long fileSizeInBytes = response.ContentLength;
                int fileSizeInKB = (int)Math.Round(fileSizeInBytes / 1024.0);
                var filesize = fileSizeInKB + "Kb";

                responseStream.CopyTo(memoryStream);
                memoryStream.Seek(0, SeekOrigin.Begin);

                return new FileDetailDto
                {
                    FileData = memoryStream.ToArray(),
                    FileName = fileName,
                    ContentType = contentType,
                    FileSizeInKb = filesize,
                    FileSizeInBytes = fileSizeInBytes,
                };
            }
        }

        private static bool DoesFileExists(AmazonS3Client client, string bucketName, string fileKey)
        {
            var isBucketExists = AmazonS3Util.DoesS3BucketExistV2Async(client, bucketName)
                .GetAwaiter()
                .GetResult();

            if (!isBucketExists)
                return false;

            var request = new ListObjectsV2Request
            {
                BucketName = bucketName,
                Prefix = fileKey,
                MaxKeys = 1
            };

            var response = client.ListObjectsV2Async(request)
                .GetAwaiter()
                .GetResult();

            return (response.S3Objects.Count > 0);
        }

        private static bool UploadFileToS3Bucket(AwsS3OptionsDto s3Otions, string fileKey, byte[] binaryData)
        {
            using var client = GetAmazonS3Client(s3Otions.AccessKey, s3Otions.SecretKey, s3Otions.RegionName);

            var isBucketExists = AmazonS3Util.DoesS3BucketExistV2Async(client, s3Otions.BucketName)
                .GetAwaiter()
                .GetResult();

            if (!isBucketExists)
                return false;

            using (var transferUtility = new TransferUtility(client))
            {
                var request = new TransferUtilityUploadRequest
                {
                    BucketName = s3Otions.BucketName,
                    Key = fileKey,
                    InputStream = new MemoryStream(binaryData),
                };

                transferUtility.UploadAsync(request)
                    .GetAwaiter()
                    .GetResult();
            }

            return true;
        }

        private static AmazonS3Client GetAmazonS3Client(string accessKey, string secretKey, string regionName)
        {
            var chain = new CredentialProfileStoreChain();

            chain.TryGetAWSCredentials("default", out AWSCredentials awsCredentials);

            if (awsCredentials != null)
                return new AmazonS3Client(awsCredentials, RegionEndpoint.GetBySystemName(regionName));

            return new AmazonS3Client(accessKey, secretKey, RegionEndpoint.GetBySystemName(regionName));
        }

        private static (string uniqueFileName, byte[] binaryData) GetFileNameWithContents(string base64FileData)
        {
            var fileExtension = base64FileData.Split(";")[0]
                .Split(":")[1]
                .Split("/")[1];

            var base64Data = base64FileData.Split(',')[1];
            var binaryData = Convert.FromBase64String(base64Data);
            var uniqueFileName = $"{Guid.NewGuid().ToString()}.{fileExtension}";

            return (uniqueFileName, binaryData);
        }

        private static FileDetailDto GetSinglePixelPNGFile()
        {
            var bytes = Convert.FromBase64String("iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAQAAAC1HAwCAAAAC0lEQVR42mP8Xw8AAoMBgDTD2qgAAAAASUVORK5CYII=");

            long fileSizeInBytes = bytes.Length;
            int fileSizeInKB = (int)Math.Round(fileSizeInBytes / 1024.0);
            var filesize = fileSizeInKB + "Kb";

            return new FileDetailDto
            {
                FileData = bytes,
                ContentType = "image/png",
                FileName = "not-found.png",
                FileSizeInKb = filesize,
                FileSizeInBytes = fileSizeInBytes,
            };
        }
    }
}
