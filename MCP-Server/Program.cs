using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using ModelContextProtocol.Server;
using Serilog;
using Serilog.Events;

namespace MCP_Server
{
    class Program
    {
        static async Task Main(string[] args)
        {
            var builder = Host.CreateApplicationBuilder(args);

            // 1. Cấu hình Serilog
            // QUAN TRỌNG: Log phải bắn ra Stderr (Console.Error), KHÔNG được bắn ra Stdout
            // Vì Stdout dùng để giao tiếp JSON-RPC với Client
            Log.Logger = new LoggerConfiguration()
                .WriteTo.Console(standardErrorFromLevel: LogEventLevel.Verbose) // Chuyển hết log sang Stderr
                .CreateLogger();

            builder.Services.AddSerilog();

            // 2. Đăng ký MCP Server
            builder.Services.AddMcpServer()
                .WithStdioServerTransport() // Giao tiếp qua Stdio
                .WithToolsFromAssembly();   // Tự động tìm Tools trong project (ConnectorTools.cs)

            var host = builder.Build();

            // 3. Chạy Server
            // Log.Information("MCP Server Started..."); 
            await host.RunAsync();
        }
    }
}
