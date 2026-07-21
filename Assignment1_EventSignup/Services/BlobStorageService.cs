using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;

namespace Assignment1_EventSignup.Services
{
    public class BlobStorageService
    {
        private readonly BlobContainerClient _containerClient;

        public BlobStorageService(IConfiguration configuration)
        {
            string? connectionString =
                configuration.GetConnectionString("AzureBlobStorage");

            if (string.IsNullOrWhiteSpace(connectionString))
            {
                throw new InvalidOperationException(
                    "Azure Blob Storage connection string is missing.");
            }

            var blobServiceClient =
                new BlobServiceClient(connectionString);

            _containerClient =
                blobServiceClient.GetBlobContainerClient("eventbanners");
        }

        public async Task<string> UploadAsync(IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                throw new ArgumentException("A file is required.");
            }

            string extension = Path.GetExtension(file.FileName);

            string uniqueFileName =
                $"{Guid.NewGuid()}{extension}";

            BlobClient blobClient =
                _containerClient.GetBlobClient(uniqueFileName);

            var uploadOptions = new BlobUploadOptions
            {
                HttpHeaders = new BlobHttpHeaders
                {
                    ContentType = file.ContentType
                }
            };

            await using Stream stream = file.OpenReadStream();

            await blobClient.UploadAsync(
                stream,
                uploadOptions);

            return blobClient.Uri.ToString();
        }
    }
}