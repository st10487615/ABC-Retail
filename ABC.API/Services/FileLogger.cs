using Azure;
using Azure.Storage.Files.Shares;
using Azure.Storage.Files.Shares.Models;

namespace ABC.API.Services
{
    public class FileLogger
    {
        private readonly ShareClient _share;

        public FileLogger(ShareClient share)
        {
            _share = share;
            _share.CreateIfNotExists();
        }

        /// <summary>
        /// Create a new log file with the given content.
        /// Each call generates a new file.
        /// </summary>
        public async Task CreateNewLogAsync(string content)
        {
            var dir = _share.GetRootDirectoryClient();

            // Generate unique file name using timestamp
            var timestamp = DateTime.UtcNow.ToString("yyyyMMdd_HHmmssfff");
            var fileName = $"Log_{timestamp}.txt";

            var file = dir.GetFileClient(fileName);
            var bytes = System.Text.Encoding.UTF8.GetBytes(content + Environment.NewLine);

            await file.CreateAsync(bytes.Length);

            using var ms = new MemoryStream(bytes);
            await file.UploadRangeAsync(new HttpRange(0, bytes.Length), ms);
        }

        /// <summary>
        /// List all log files in the root directory.
        /// </summary>
        public async Task<List<string>> ListFilesAsync()
        {
            var dir = _share.GetRootDirectoryClient();
            var result = new List<string>();
            await foreach (var item in dir.GetFilesAndDirectoriesAsync())
            {
                if (!item.IsDirectory)
                    result.Add(item.Name);
            }
            return result;
        }

        /// <summary>
        /// Read the content of a log file.
        /// </summary>
        public async Task<string> ReadFileAsync(string fileName)
        {
            var dir = _share.GetRootDirectoryClient();
            var file = dir.GetFileClient(fileName);

            if (!await file.ExistsAsync())
                return string.Empty;

            var download = await file.DownloadAsync();
            using var reader = new StreamReader(download.Value.Content);
            return await reader.ReadToEndAsync();
        }
    }
}
