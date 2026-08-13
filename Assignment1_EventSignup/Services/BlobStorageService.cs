using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;

namespace Assignment1_EventSignup.Services
{
    public class BlobStorageService
    {
        private readonly BlobContainerClient? _containerClient;
        private readonly IWebHostEnvironment _environment;

        public BlobStorageService(
            IConfiguration configuration,
            IWebHostEnvironment environment)
        {
            _environment = environment;

            string? connectionString =
                configuration.GetConnectionString("AzureBlobStorage");

            if (!string.IsNullOrWhiteSpace(connectionString))
            {
                var blobServiceClient =
                    new BlobServiceClient(connectionString);

                _containerClient =
                    blobServiceClient.GetBlobContainerClient("eventbanners");
            }
        }

        public async Task<string> UploadAsync(IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                throw new ArgumentException("A file is required.");
            }

            if (_containerClient != null)
            {
                return await UploadToBlobAsync(file);
            }

            return await UploadToLocalAsync(file);
        }

        private async Task<string> UploadToBlobAsync(IFormFile file)
        {
            string extension = Path.GetExtension(file.FileName);

            string uniqueFileName =
                $"{Guid.NewGuid()}{extension}";

            BlobClient blobClient =
                _containerClient!.GetBlobClient(uniqueFileName);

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

        private async Task<string> UploadToLocalAsync(IFormFile file)
        {
            string uploadsFolder = Path.Combine(
                _environment.WebRootPath,
                "uploads",
                "eventbanners");

            Directory.CreateDirectory(uploadsFolder);

            string uniqueFileName =
                $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";

            string filePath = Path.Combine(uploadsFolder, uniqueFileName);

            await using Stream outputStream = File.Create(filePath);
            await file.CopyToAsync(outputStream);

            return $"/uploads/eventbanners/{uniqueFileName}";
        }
    }
}