using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace MoltenCore.Data.SQL.Entities.Owned
{
    [Owned]
    public class UploadedFile : UploadedFileBase
    {
    }
    public class UploadedFileBase
    {
        public UploadedFileBase() { }
        public long Size { get; set; }
        [MaxLength(300)]
        public string FilePath { get; set; }
        [MaxLength(120)]
        public string OriginalFileName { get; set; }
        [MaxLength(25)]
        public string Extension { get; set; }
        public DateTime Uploaded { get; set; }
        public int Version { get; set; }

        public string WebPath(BaseEntity parent)
        {
            return null;
        }

        // Update: 11-08-2025 | Format size dengan desimal, By Nur Cholis
        public string FileSizeString()
        {
            double size = Size;
            string[] units = { "Bytes", "KB", "MB", "GB", "TB" };
            int i = 0;
            while (size >= 1024 && i < units.Length - 1) { size /= 1024; i++; }
            return i == 0 ? $"{(long)size} {units[i]}" : $"{size:0.##} {units[i]}";
        }

        // Update: 11-08-2025 | Null-safe & pakai extension saja, By Nur Cholis
        public string Icon()
        {
            var ext = (Path.GetExtension(OriginalFileName ?? "") ?? "").ToLowerInvariant();
            if (ext == ".txt") return "fa fa-file-alt";
            if (ext == ".mp4") return "fa fa-file-video";
            if (ext == ".mp3" || ext == ".wav") return "fa fa-file-audio";
            if (ext == ".xls" || ext == ".xlsx") return "fa fa-file-excel";
            if (ext == ".doc" || ext == ".docx") return "fa fa-file-word";
            if (ext == ".pdf") return "fa fa-file-pdf";
            if (ext is ".html" or ".htm" or ".css" or ".cs" or ".js") return "fa fa-file-code";
            if (ext is ".zip" or ".rar" or ".7z") return "fa fa-file-archive";
            if (ext is ".jpg" or ".jpeg" or ".png" or ".gif") return "fa fa-file-image";
            return "fa fa-file";
        }

        [MaxLength(60)]
        public string MD5Hash { get; set; }

        public static string CalculateMD5(byte[] bytes)
        {
            byte[] hash;
            using (var md5 = MD5.Create())
            {
                md5.TransformFinalBlock(bytes, 0, bytes.Length);
                hash = md5.Hash;
                return Convert.ToBase64String(hash);
            }
        }

        public static string CalculateMD5(string filepath)
        {
            using (var md5 = MD5.Create())
            {
                using (var stream = File.OpenRead(filepath))
                {
                    return Convert.ToBase64String(md5.ComputeHash(stream));
                }
            }
        }

        // Update: 11-08-2025 | Cek eksistensi file fisik, By Nur Cholis
        public bool HasFile => !string.IsNullOrEmpty(FilePath) && File.Exists(FilePath);

        public virtual void WriteFile(string tmpPath, string originalFilename, string fileFolder, PropertyInfo pi)
        {
            try
            {
                // Pastikan fileFolder disusun benar
                // Misal kalau kamu tahu root wwwroot-nya:
                // var root = env.WebRootPath; // dari IHostEnvironment
                // var fileFolder = Path.Combine(root, "public");

                // HINDARI segmen yang diawali "\" atau "/"
                // Kalau variabel fileFolder sudah datang dengan backslash, normalkan:
                fileFolder = fileFolder.Replace('\\', Path.DirectorySeparatorChar);

                Extension = Path.GetExtension(originalFilename)?.TrimStart('.').ToLowerInvariant() ?? "";

                var namePattern = "STA-FRM--[type]--[property]--[guid]--[date]--[time]--[original]";
                var guidString = Guid.NewGuid().ToString();
                var now = DateTime.Now;
                var dateString = now.ToString("yyyy-MM-dd");
                var timeString = now.ToString("HH-mm-ss");
                var propString = pi?.Name ?? "PROP";
                var typeString = pi?.DeclaringType?.Name ?? "TYPE";

                // sertakan nama asli (tanpa path) ke placeholder [original]
                var safeOriginal = Path.GetFileNameWithoutExtension(originalFilename);

                var newName = namePattern
                    .Replace("[guid]", guidString)
                    .Replace("[type]", typeString)
                    .Replace("[property]", propString)
                    .Replace("[date]", dateString)
                    .Replace("[time]", timeString)
                    .Replace("[original]", safeOriginal) + "." + Extension;

                Directory.CreateDirectory(fileFolder);

                Version++;
                OriginalFileName = Path.GetFileName(originalFilename);

                Console.WriteLine($"Original File name to newName: {OriginalFileName} -> {newName}");
                Console.WriteLine($"tmpPath: {tmpPath}");
                Console.WriteLine($"fileFolder: {fileFolder}");

                MD5Hash = CalculateMD5(tmpPath);
                Size = new FileInfo(tmpPath).Length;
                Uploaded = now;

                // Gunakan Path.Combine, jangan pakai "..."
                FilePath = Path.Combine(fileFolder, newName);

                Console.WriteLine($"FilePath: {FilePath}");
                File.Copy(tmpPath, FilePath, overwrite: true);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"WriteFile error: {ex}");
                // pertimbangkan untuk lempar ulang atau logging proper
            }
        }



        public virtual void ClearFile()
        {
            try
            {
                File.Delete(FilePath);
            }
            catch
            {

            }
        }

        public byte[] GetGytes()
        {
            try
            {
                return File.ReadAllBytes(FilePath);
            }
            catch
            {
                return null;
            }
        }

        public string MimeType()
        {
            return "";
        }
    }
}
