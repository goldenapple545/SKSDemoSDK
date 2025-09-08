using System.IO;
using System.Threading.Tasks;
using Content.Module.DronesModule.Scripts.Services.IO;
using UnityEngine;

namespace Services.MetricSystem.MetricExporter
{
    public class FileSystemMetricExporter: IMetricExporter
    {
        private readonly string _folderPath;
        private readonly string _fileExtension;

        public FileSystemMetricExporter(string folderPath, string fileExtension)
        {
            _folderPath = folderPath;
            _fileExtension = fileExtension;
        }
        
        public async Task<string> LoadAsync(string key)
        {
            string filePath = GetFilePath(key);
            return await File.ReadAllTextAsync(filePath);
        }
        
        public async Task ExportAsync(string key, string data)
        {
            string filePath = GetFullPath(key);
            Debug.Log("Start save");

            IO.WriteData(key, data);
            var fileInfo = new FileInfo(filePath);
            Debug.Log($"Save metrics to {filePath}");
            Debug.Log($"File size: {fileInfo.Length} bytes");
        }

        private string GetFilePath(string key) => 
            Path.Combine(_folderPath, key) + "." + _fileExtension;
        
        private string GetFullPath(string FileName) => Application.persistentDataPath + "/" + FileName + ".json";
    }
}