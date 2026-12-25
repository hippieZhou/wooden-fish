using System.Text;
using WoodenFishApp.Core.Helpers;

namespace WoodenFishApp.Core.Services.Impl;

public class FileService : IFileService
{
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
}
