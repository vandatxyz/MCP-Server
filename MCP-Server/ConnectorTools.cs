using ModelContextProtocol.Server;
using System.ComponentModel;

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
    }
}
