using System;
using System.IO;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;

namespace MoltenCore.Utility
{
    public static class ImageTextExtractor
    {
        //private static readonly string ApiUrl = "http://localhost:5050/ocr"; // Ganti dengan IP/port server jika perlu
        private static readonly string ApiUrl = "http://172.29.64.10:5050/ocr"; // Ganti dengan IP/port server jika perlu
        private static readonly string ApiKey = "RAHASIA_API_KAMU_123"; // Sesuaikan dengan API key kamu

        public static async Task<string> ConvertImageToTextAsync(string imagePath)
        {
            if (!File.Exists(imagePath))
                throw new FileNotFoundException($"Image file not found: {imagePath}");

            using var httpClient = new HttpClient();
            httpClient.DefaultRequestHeaders.Add("x-api-key", ApiKey);

            using var content = new MultipartFormDataContent();
            using var fileContent = new ByteArrayContent(File.ReadAllBytes(imagePath));
            Console.WriteLine($"[DEBUG] Uploading image: {imagePath}");
            Console.WriteLine($"[DEBUG] File size: {fileContent.Headers.ContentLength} bytes");
            Console.WriteLine($"[DEBUG] File name: {Path.GetFileName(imagePath)}");
            Console.WriteLine($"[DEBUG] Content type: {fileContent.Headers.ContentType}");
            Console.WriteLine($"[DEBUG] API URL: {ApiUrl}");
            Console.WriteLine($"[DEBUG] {fileContent}");
            fileContent.Headers.ContentType = MediaTypeHeaderValue.Parse("image/jpeg"); // atau image/png sesuai file

            content.Add(fileContent, "file", Path.GetFileName(imagePath));

            try
            {
                Console.WriteLine($"[DEBUG] HTTP content: {content}");
                var response = await httpClient.PostAsync(ApiUrl, content);
                response.EnsureSuccessStatusCode();

                var json = await response.Content.ReadAsStringAsync();
                Console.WriteLine("OCR Response JSON:");
                Console.WriteLine(json);
                return json; // JSON string berisi hasil pola match
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine("OCR REST API request failed:");
                Console.Error.WriteLine(ex.Message);
                throw;
            }
        }
    }
}