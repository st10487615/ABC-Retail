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
        /// Append a line to a log file in Azure File Share.
        /// If the file doesn’t exist, it will be created.
        /// </summary>
        public async Task AppendLogAsync(string fileName, string line)
        {
            var dir = _share.GetRootDirectoryClient();
            var file = dir.GetFileClient(fileName);

            var appendBytes = System.Text.Encoding.UTF8.GetBytes(line + Environment.NewLine);

            if (!await file.ExistsAsync())
            {
                // first time → create file and write the content
                await file.CreateAsync(appendBytes.Length);
                using var msFirst = new MemoryStream(appendBytes);
                await file.UploadRangeAsync(new HttpRange(0, appendBytes.Length), msFirst);
                return;
            }

            // file exists → download existing content
            var props = await file.GetPropertiesAsync();
            long oldSize = props.Value.ContentLength;
            long newSize = oldSize + appendBytes.Length;

            var download = await file.DownloadAsync();
            using var existing = new MemoryStream();
            await download.Value.Content.CopyToAsync(existing);

            // append the new line in memory
            existing.Write(appendBytes, 0, appendBytes.Length);
            existing.Position = 0;

            // recreate file with new size
            await file.CreateAsync(newSize);
            await file.UploadRangeAsync(new HttpRange(0, newSize), existing);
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
