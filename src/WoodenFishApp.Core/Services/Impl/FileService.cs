using System.Text;
using WoodenFishApp.Core.Helpers;

namespace WoodenFishApp.Core.Services.Impl;

public class FileService : IFileService
{
    private const int CopyBufferSize = 1024 * 1024;

    public async Task<T> Read<T>(string folderPath, string fileName)
    {
        var path = Path.Combine(folderPath, fileName);
        if (File.Exists(path))
        {
            var json = File.ReadAllText(path);
            return await Json.ToObjectAsync<T>(json);
        }

        return default;
    }

    public async Task Save<T>(string folderPath, string fileName, T content)
    {
        if (!Directory.Exists(folderPath))
        {
            Directory.CreateDirectory(folderPath);
        }

        var fileContent = await Json.StringifyAsync(content);
        File.WriteAllText(Path.Combine(folderPath, fileName), fileContent, Encoding.UTF8);
    }

    public void Delete(string folderPath, string fileName)
    {
        if (fileName != null && File.Exists(Path.Combine(folderPath, fileName)))
        {
            File.Delete(Path.Combine(folderPath, fileName));
        }
    }

    public async Task CopyFileWithProgressAsync(
        string sourceFilePath,
        string destinationFilePath,
        IProgress<ProgressChanged>? progress = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(sourceFilePath);
        ArgumentException.ThrowIfNullOrWhiteSpace(destinationFilePath);

        var sourcePath = Path.GetFullPath(sourceFilePath);
        var destPath = Path.GetFullPath(destinationFilePath);

        if (!File.Exists(sourcePath))
        {
            throw new FileNotFoundException("Source file was not found.", sourcePath);
        }

        if (string.Equals(sourcePath, destPath, StringComparison.OrdinalIgnoreCase))
        {
            var length = new FileInfo(sourcePath).Length;
            progress?.Report(new ProgressChanged(length, length));
            return;
        }

        var destDirectory = Path.GetDirectoryName(destPath);
        if (!string.IsNullOrEmpty(destDirectory))
        {
            Directory.CreateDirectory(destDirectory);
        }

        var totalBytes = new FileInfo(sourcePath).Length;
        progress?.Report(new ProgressChanged(0, totalBytes));

        await using (var sourceStream = new FileStream(
                         sourcePath,
                         FileMode.Open,
                         FileAccess.Read,
                         FileShare.Read,
                         bufferSize: CopyBufferSize,
                         options: FileOptions.Asynchronous | FileOptions.SequentialScan))
        await using (var destStream = new FileStream(
                         destPath,
                         FileMode.Create,
                         FileAccess.Write,
                         FileShare.None,
                         bufferSize: CopyBufferSize,
                         options: FileOptions.Asynchronous | FileOptions.SequentialScan))
        {
            var buffer = new byte[CopyBufferSize];
            long copied = 0;
            while (true)
            {
                var read = await sourceStream.ReadAsync(buffer.AsMemory(0, buffer.Length), cancellationToken).ConfigureAwait(false);
                if (read == 0)
                {
                    break;
                }

                await destStream.WriteAsync(buffer.AsMemory(0, read), cancellationToken).ConfigureAwait(false);
                copied += read;
                progress?.Report(new ProgressChanged(copied, totalBytes));
            }
        }

        progress?.Report(new ProgressChanged(totalBytes, totalBytes));
    }
}
