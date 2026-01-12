namespace BackTemplate.Net10.Interfaces
{
    public interface IFileService
    {
        Task<string> PostMultipleFile(List<IFormFile> files, string filepath, string compresstype = "FilesWithoutCompressing");
        Task<byte[]> GetFile(string filename, string compresstype = "FilesWithoutCompressing");
        Task<byte[]> GetFile2(string folder, string filename);
        Task<string> SaveMultipleFile(List<IFormFile> files, string filepath, string compresstype = "FilesWithoutCompressing");
        string ExcelParsing();
    }
}
