using Azure.Storage;
using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using Azure.Storage.Sas;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Naava.Application.Storage.Helper;
using Naava.Application.Storage.Interface;
using System.Security.Cryptography;

namespace Naava.Application.Storage.Service
{
    public class StorageService : IStorageService
    {
        private readonly IConfiguration _configuration;
        public StorageService(IConfiguration configuration)
        {
            _configuration = configuration;
        }
        public async Task<string> DeleteDocumentAsync(string fileName)
        {
            FileDetails response = new();
            var connectionString = _configuration["AzureStorage:BlobConnectionString"];
            var containerName = _configuration["AzureStorage:ContainerName"];
            var container = new BlobContainerClient(connectionString, containerName);
            var blob = container.GetBlobClient(fileName);
            if (blob.Exists())
            {
                try
                {
                    await blob.DeleteAsync();
                }
                catch (Exception exp) { }
                return "200";
            }
            else
            {
                return "404";
            }
        }

        public async Task<string> DowloadDocumentByUri(string Uri)
        {
            try
            {
                FileDetails response = new();
                var AccountKey = _configuration["AzureStorage:AccountKey"];
                BlobUriBuilder blobUriBuilder = new BlobUriBuilder(new Uri(Uri));
                BlobSasBuilder sasBuilder = new BlobSasBuilder()
                {

                    BlobContainerName = blobUriBuilder.BlobContainerName,
                    BlobName = blobUriBuilder.BlobName,
                    Resource = "b",
                    ExpiresOn = DateTimeOffset.UtcNow.AddMinutes(5),
                    StartsOn = DateTimeOffset.UtcNow,
                };
                sasBuilder.SetPermissions(BlobSasPermissions.Read);
                string sasToken = sasBuilder.ToSasQueryParameters(new StorageSharedKeyCredential(blobUriBuilder.AccountName, AccountKey)).ToString();
                string blobWithSas = $"{Uri}?{sasToken}";
                BlobClient blobUriWithSas = new BlobClient(new Uri(blobWithSas));
                BlobDownloadInfo downloadInfo = await blobUriWithSas.DownloadAsync();
                if (downloadInfo.Details.Metadata.TryGetValue("MD5Checksum", out string storedMD5Checksum))
                {
                    using (var md5 = MD5.Create())
                    using (MemoryStream memoryStream = new MemoryStream())
                    {
                        //downloadInfo.Content.Timeout = TimeSpan.FromMinutes(5);
                        await downloadInfo.Content.CopyToAsync(memoryStream);
                        byte[] md5Hash = md5.ComputeHash(memoryStream);
                        string recalculatedMD5Checksum = BitConverter.ToString(md5Hash).Replace("-", "").ToLower();
                        if (recalculatedMD5Checksum == storedMD5Checksum)
                        {
                            byte[] bytes = memoryStream.ToArray();
                            string base64fileData = Convert.ToBase64String(bytes);
                            return base64fileData;
                        }
                        else
                        {
                            return "Corrupted File";
                        }
                    }
                }

            }
            catch (Exception ex) { }
            return "";
        }



        public async Task<FileDetails> UploadFile(IFormFile file)
        {
            string MD5CheckSome;

            var connectionString = _configuration["AzureStorage:BlobConnectionString"];
            FileDetails response = new();
            string containersName = GetFileExtension(file.FileName);
            if (!string.IsNullOrEmpty(containersName))
            {
                try
                {
                    var container = new BlobContainerClient(connectionString, containersName);
                    var blob = container.GetBlobClient(file.FileName);
                    using (var stream = file.OpenReadStream())
                    {
                        await blob.UploadAsync(stream, true);
                        response.Url = blob.Uri.AbsoluteUri;
                        using (var md5 = MD5.Create())
                        {
                            byte[] md5Hash = md5.ComputeHash(stream);
                            MD5CheckSome = BitConverter.ToString(md5Hash).Replace("-", "").ToLower();
                        }
                        var metadata = new Dictionary<string, string>
                        {
                            { "MD5Checksum", MD5CheckSome }
                        };
                        blob.SetMetadata(metadata);
                    }
                    response.Name = file.FileName;
                    response.Format = file.ContentType;
                }
                catch (Exception ex)
                {

                }
            }

            return response;
        }

        public async Task<FileDetails> UploadMultipleFiles(List<IFormFile> files)
        {
            var connectionString = _configuration["AzureStorage:BlobConnectionString"];
            FileDetails response = new();
            foreach (var file in files)
            {
                string containersName = GetFileExtension(file.FileName);
                if (!string.IsNullOrEmpty(containersName))
                {
                    try
                    {
                        var container = new BlobContainerClient(connectionString, containersName);
                        var blob = container.GetBlobClient(file.FileName);
                        using (var stream = file.OpenReadStream())
                        {
                            await blob.UploadAsync(stream, true);
                            response.Url = blob.Uri.AbsoluteUri;
                        }
                        response.Name = file.FileName;
                        response.Format = file.ContentType;
                    }
                    catch (Exception ex)
                    {

                    }
                }
            }


            return response;
        }
        #region Private method
        private string GetFileExtension(string filename)
        {
            string[] docExtensions = { ".pdf", ".docx", ".doc", ".xlsx", ".txt", ".png", ".jpeg", ".jpg", ".avif", ".mp4", ".avi", ".mkv", ".webm", ".csv" };

            string fileExtension = Path.GetExtension(filename);

            if (docExtensions.Contains(fileExtension))
            {
                return _configuration["AzureStorage:ContainerName"];

            }
            else
            {
                return null;
            }
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="file"></param>
        /// <returns></returns>

        #endregion
    }
}
