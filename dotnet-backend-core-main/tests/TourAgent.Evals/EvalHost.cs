using System.Globalization;
using System.Text.Json;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Npgsql;
using TourAgent.Application;
using TourAgent.Application.Abstractions;
using TourAgent.Domain.Settings;
using TourAgent.Infrastructure;

namespace TourAgent.Evals;

/// <summary>
/// Dựng DI container thật (Application + Infrastructure) trỏ vào schema 'eval' của Supabase.
/// Tự động đọc DefaultConnection từ TourAgent.Api và llm_settings từ public.system_settings
/// để chạy được ngay mà không cần set biến môi trường thủ công.
/// </summary>
public static class EvalHost
{
    private const string ConnectionOverrideEnvVar = "EVAL_DB_CONNECTION";
    private const string EvalSchemaName = "eval";
    private const string LlmSettingsKey = "llm_settings";

    /// <summary>
    /// Dựng ServiceProvider trỏ vào schema 'eval' và tự động nạp cấu hình LLM từ hệ thống.
    /// </summary>
    /// <returns>ServiceProvider đã cấu hình LLM thật và DB schema eval.</returns>
    /// <exception cref="InvalidOperationException">Không tìm thấy DefaultConnection hoặc chưa cấu hình llm_settings.</exception>
    public static ServiceProvider Build()
    {
        var evalConnectionString = ResolveEvalConnectionString();
        var publicLlmSettings = TryLoadLlmSettingsFromPublicSchema(evalConnectionString);

        var configValues = new Dictionary<string, string?>
        {
            ["ConnectionStrings:DefaultConnection"] = evalConnectionString
        };

        if (publicLlmSettings is not null)
        {
            ApplyLlmSettingsToConfig(configValues, publicLlmSettings);
        }

        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(configValues)
            .Build();

        var services = new ServiceCollection();
        services.AddSingleton<IConfiguration>(configuration);
        services.AddLogging(builder => builder.SetMinimumLevel(LogLevel.Warning));
        services.AddApplication();
        services.AddInfrastructure(configuration);

        var provider = services.BuildServiceProvider();
        var settingsStore = provider.GetRequiredService<ILlmSettingsStore>();

        // Đồng bộ lại nếu eval.system_settings đang giữ cấu hình cũ hơn public.system_settings
        if (publicLlmSettings is not null && !string.IsNullOrWhiteSpace(publicLlmSettings.ApiKey))
        {
            var current = settingsStore.GetSettings();
            if (!string.Equals(current.ApiKey, publicLlmSettings.ApiKey, StringComparison.Ordinal) ||
                !string.Equals(current.Model, publicLlmSettings.Model, StringComparison.Ordinal) ||
                !string.Equals(current.Driver, publicLlmSettings.Driver, StringComparison.OrdinalIgnoreCase))
            {
                settingsStore.UpdateSettingsAsync(
                    publicLlmSettings.ApiKey,
                    publicLlmSettings.Model,
                    publicLlmSettings.BaseUrl,
                    publicLlmSettings.Temperature,
                    publicLlmSettings.Driver).GetAwaiter().GetResult();
            }
        }

        var llm = settingsStore.GetSettings();
        if (string.IsNullOrWhiteSpace(llm.ApiKey))
        {
            throw new InvalidOperationException(
                "Chưa tìm thấy API key LLM trong bảng public.system_settings (key='llm_settings') hoặc biến môi trường.");
        }

        Console.WriteLine($"LLM: driver={llm.Driver}, model={llm.Model}, baseUrl={llm.BaseUrl}, key={settingsStore.GetMaskedApiKey()}");
        return provider;
    }

    /// <summary>
    /// Thực thi <c>db/eval_seed.sql</c> trên schema <c>eval</c> để đưa toàn bộ dữ liệu về trạng thái seed chuẩn.
    /// </summary>
    /// <param name="cancellationToken">Token hủy.</param>
    /// <exception cref="FileNotFoundException">Không tìm thấy file <c>db/eval_seed.sql</c>.</exception>
    public static async Task ResetSeedDatabaseAsync(CancellationToken cancellationToken = default)
    {
        var seedPath = ResolveSeedSqlPath();
        var seedSql = await File.ReadAllTextAsync(seedPath, cancellationToken);
        var evalConnectionString = ResolveEvalConnectionString();

        await using var connection = new NpgsqlConnection(evalConnectionString);
        await connection.OpenAsync(cancellationToken);

        await using var command = new NpgsqlCommand(seedSql, connection);
        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    /// <summary>
    /// Tìm đường dẫn file <c>eval_seed.sql</c> trong thư mục output hoặc đi ngược từ thư mục chạy hiện tại.
    /// </summary>
    /// <returns>Đường dẫn tuyệt đối tới file <c>eval_seed.sql</c>.</returns>
    /// <exception cref="FileNotFoundException">Khi không tìm thấy file.</exception>
    private static string ResolveSeedSqlPath()
    {
        var outputSeedPath = Path.Combine(AppContext.BaseDirectory, "db", "eval_seed.sql");
        if (File.Exists(outputSeedPath))
        {
            return outputSeedPath;
        }

        var candidateRelativePaths = new[]
        {
            Path.Combine("db", "eval_seed.sql"),
            Path.Combine("dotnet-backend-core-main", "db", "eval_seed.sql")
        };

        var searchRoots = new[] { Directory.GetCurrentDirectory(), AppContext.BaseDirectory };
        foreach (var root in searchRoots)
        {
            var current = new DirectoryInfo(root);
            for (var depth = 0; depth < 8 && current is not null; depth++, current = current.Parent)
            {
                foreach (var relativePath in candidateRelativePaths)
                {
                    var fullPath = Path.Combine(current.FullName, relativePath);
                    if (File.Exists(fullPath))
                    {
                        return fullPath;
                    }
                }
            }
        }

        throw new FileNotFoundException("Không tìm thấy file db/eval_seed.sql để reset dữ liệu schema eval.", outputSeedPath);
    }

    /// <summary>
    /// Tìm DefaultConnection (ưu tiên env EVAL_DB_CONNECTION, sau đó đến appsettings.Development.json / appsettings.json của TourAgent.Api)
    /// và ép cứng SearchPath=eval để cô lập hoàn toàn khỏi schema public.
    /// </summary>
    /// <returns>Connection string đã gắn Search Path=eval.</returns>
    /// <exception cref="InvalidOperationException">Khi không tìm thấy connection string hợp lệ.</exception>
    private static string ResolveEvalConnectionString()
    {
        var rawConnection = Environment.GetEnvironmentVariable(ConnectionOverrideEnvVar);
        if (string.IsNullOrWhiteSpace(rawConnection))
        {
            rawConnection = ReadDefaultConnectionFromApiAppSettings();
        }

        if (string.IsNullOrWhiteSpace(rawConnection))
        {
            throw new InvalidOperationException(
                "Không tìm thấy ConnectionStrings:DefaultConnection trong TourAgent.Api/appsettings*.json và không có biến môi trường EVAL_DB_CONNECTION.");
        }

        var builder = new NpgsqlConnectionStringBuilder(rawConnection)
        {
            SearchPath = EvalSchemaName
        };

        return builder.ConnectionString;
    }

    /// <summary>
    /// Dò tìm file appsettings.Development.json và appsettings.json của TourAgent.Api từ thư mục chạy hiện tại
    /// và đọc giá trị ConnectionStrings:DefaultConnection.
    /// </summary>
    /// <returns>Chuỗi kết nối nếu tìm thấy và không rỗng, ngược lại trả về null.</returns>
    private static string? ReadDefaultConnectionFromApiAppSettings()
    {
        var candidateRelativePaths = new[]
        {
            Path.Combine("src", "TourAgent.Api", "appsettings.Development.json"),
            Path.Combine("src", "TourAgent.Api", "appsettings.json"),
            Path.Combine("dotnet-backend-core-main", "src", "TourAgent.Api", "appsettings.Development.json"),
            Path.Combine("dotnet-backend-core-main", "src", "TourAgent.Api", "appsettings.json")
        };

        var searchRoots = new[] { Directory.GetCurrentDirectory(), AppContext.BaseDirectory };
        foreach (var root in searchRoots)
        {
            var current = new DirectoryInfo(root);
            for (var depth = 0; depth < 8 && current is not null; depth++, current = current.Parent)
            {
                foreach (var relativePath in candidateRelativePaths)
                {
                    var fullPath = Path.Combine(current.FullName, relativePath);
                    var connectionString = TryExtractDefaultConnection(fullPath);
                    if (!string.IsNullOrWhiteSpace(connectionString))
                    {
                        return connectionString;
                    }
                }
            }
        }

        return null;
    }

    /// <summary>
    /// Đọc trường ConnectionStrings.DefaultConnection từ một file JSON appsettings cụ thể.
    /// </summary>
    /// <param name="filePath">Đường dẫn tuyệt đối tới file appsettings.</param>
    /// <returns>Giá trị DefaultConnection nếu hợp lệ, ngược lại null.</returns>
    private static string? TryExtractDefaultConnection(string filePath)
    {
        if (!File.Exists(filePath))
        {
            return null;
        }

        try
        {
            using var document = JsonDocument.Parse(File.ReadAllText(filePath));
            if (document.RootElement.TryGetProperty("ConnectionStrings", out var connections) &&
                connections.TryGetProperty("DefaultConnection", out var defaultConn) &&
                defaultConn.ValueKind == JsonValueKind.String)
            {
                return defaultConn.GetString();
            }
        }
        catch (Exception)
        {
            return null;
        }

        return null;
    }

    /// <summary>
    /// Đọc cấu hình llm_settings trực tiếp từ bảng public.system_settings (chỉ SELECT, không ghi vào public).
    /// </summary>
    /// <param name="evalConnectionString">Chuỗi kết nối đã có thông tin host/user/password.</param>
    /// <returns>Đối tượng LlmSettings nếu đọc được, ngược lại null.</returns>
    private static LlmSettings? TryLoadLlmSettingsFromPublicSchema(string evalConnectionString)
    {
        try
        {
            var publicBuilder = new NpgsqlConnectionStringBuilder(evalConnectionString)
            {
                SearchPath = "public"
            };

            using var connection = new NpgsqlConnection(publicBuilder.ConnectionString);
            connection.Open();

            using var command = new NpgsqlCommand(
                "SELECT value FROM public.system_settings WHERE key = @key LIMIT 1",
                connection);
            command.Parameters.AddWithValue("key", LlmSettingsKey);

            var rawJson = command.ExecuteScalar() as string;
            if (string.IsNullOrWhiteSpace(rawJson))
            {
                return null;
            }

            return JsonSerializer.Deserialize<LlmSettings>(rawJson);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Cảnh báo: Không đọc được llm_settings từ public.system_settings ({ex.Message}).");
            return null;
        }
    }

    /// <summary>
    /// Ánh xạ LlmSettings vào dictionary IConfiguration để LlmSettingsStore nạp đúng provider/model/key.
    /// </summary>
    /// <param name="configValues">Dictionary cấu hình in-memory.</param>
    /// <param name="settings">Cấu hình LLM đã đọc từ database.</param>
    private static void ApplyLlmSettingsToConfig(Dictionary<string, string?> configValues, LlmSettings settings)
    {
        var isClaude = string.Equals(settings.Driver, "claude", StringComparison.OrdinalIgnoreCase)
            || (!string.IsNullOrWhiteSpace(settings.Model) &&
                (settings.Model.Contains("claude", StringComparison.OrdinalIgnoreCase) ||
                 settings.Model.Contains("haiku", StringComparison.OrdinalIgnoreCase)));

        var prefix = isClaude ? "Claude" : "DeepSeek";
        configValues["Llm:Driver"] = isClaude ? "claude" : "deepseek";

        if (!string.IsNullOrWhiteSpace(settings.ApiKey))
        {
            configValues[$"{prefix}:ApiKey"] = settings.ApiKey;
        }

        if (!string.IsNullOrWhiteSpace(settings.Model))
        {
            configValues[$"{prefix}:Model"] = settings.Model;
        }

        if (!string.IsNullOrWhiteSpace(settings.BaseUrl))
        {
            configValues[$"{prefix}:BaseUrl"] = settings.BaseUrl;
        }

        configValues[$"{prefix}:Temperature"] = settings.Temperature.ToString(CultureInfo.InvariantCulture);
    }
}
