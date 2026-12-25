namespace WoodenFishApp.Core.Services;

public interface IFileService
{
    Task<T> Read<T>(string folderPath, string fileName);

    Task Save<T>(string folderPath, string fileName, T content);
}