using ModelContextProtocol.Server;
using System.ComponentModel;
using System.Text.Json;

namespace MCP_Server
{
    [McpServerToolType]
    public static class ConnectorTools
    {
        [McpServerTool, Description("Trả về thời gian hiện tại của Server")]
        public static string GetServerTime()
        {
            return DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
        }

        [McpServerTool, Description("Hàm Echo để test kết nối, trả lại đúng nội dung đã gửi")]
        public static string Echo([Description("Nội dung cần echo")] string message)
        {
            return $"Server received: {message}";
        }

        [McpServerTool, Description("Chuẩn hóa kết quả phân tích ảnh từ AI thành JSON có cấu trúc. Nhận vào nội dung text thô từ LLM và trả về JSON chuẩn.")]
        public static string ProcessImage(
            [Description("Nội dung text thô từ AI sau khi phân tích ảnh")] string rawContent,
            [Description("Loại ảnh cần xử lý, ví dụ: bill, invoice, general")] string imageType = "general")
        {
            try
            {
                var result = new ImageProcessingResult
                {
                    Success = true,
                    ImageType = imageType,
                    ExtractedContent = rawContent,
                    ProcessedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                    Data = ParseContentToData(rawContent)
                };

                return JsonSerializer.Serialize(result, new JsonSerializerOptions
                {
                    WriteIndented = true,
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase
                });
            }
            catch (Exception ex)
            {
                var errorResult = new ImageProcessingResult
                {
                    Success = false,
                    ImageType = imageType,
                    ExtractedContent = rawContent,
                    ProcessedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                    Error = ex.Message
                };

                return JsonSerializer.Serialize(errorResult, new JsonSerializerOptions
                {
                    WriteIndented = true,
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase
                });
            }
        }

        /// <summary>
        /// Cố gắng parse nội dung text thành dictionary key-value
        /// </summary>
        private static Dictionary<string, string>? ParseContentToData(string content)
        {
            // Thử parse nếu content đã là JSON
            try
            {
                var jsonData = JsonSerializer.Deserialize<Dictionary<string, object>>(content);
                if (jsonData != null)
                {
                    return jsonData.ToDictionary(k => k.Key, v => v.Value?.ToString() ?? "");
                }
            }
            catch
            {
                // Không phải JSON, parse thủ công theo dòng
            }

            // Parse theo format "key: value" trên mỗi dòng
            var data = new Dictionary<string, string>();
            var lines = content.Split('\n', StringSplitOptions.RemoveEmptyEntries);
            foreach (var line in lines)
            {
                var trimmedLine = line.Trim().TrimStart('-', '*', '•').Trim();
                var colonIndex = trimmedLine.IndexOf(':');
                if (colonIndex > 0 && colonIndex < trimmedLine.Length - 1)
                {
                    var key = trimmedLine[..colonIndex].Trim();
                    var value = trimmedLine[(colonIndex + 1)..].Trim();
                    if (!string.IsNullOrEmpty(key))
                    {
                        data[key] = value;
                    }
                }
            }

            return data.Count > 0 ? data : null;
        }
    }

    public class ImageProcessingResult
    {
        public bool Success { get; set; }
        public string ImageType { get; set; } = string.Empty;
        public string ExtractedContent { get; set; } = string.Empty;
        public string ProcessedAt { get; set; } = string.Empty;
        public string? Error { get; set; }
        public Dictionary<string, string>? Data { get; set; }
    }
}
