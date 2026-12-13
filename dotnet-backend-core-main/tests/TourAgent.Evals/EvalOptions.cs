namespace TourAgent.Evals;

/// <summary>
/// Tùy chọn dòng lệnh của bộ eval.
/// </summary>
/// <param name="Category">Chỉ chạy các case thuộc nhóm này (null = tất cả).</param>
/// <param name="CaseId">Chỉ chạy đúng case này (null = tất cả).</param>
/// <param name="Repeat">Số lần chạy lặp mỗi case để đo độ flaky.</param>
/// <param name="OutputDirectory">Thư mục ghi báo cáo JSON.</param>
/// <param name="CasesDirectory">Thư mục chứa file case *.json.</param>
public sealed record EvalOptions(
    string? Category,
    string? CaseId,
    int Repeat,
    string OutputDirectory,
    string CasesDirectory)
{
    /// <summary>
    /// Phân tích tham số dòng lệnh: --category, --case, --repeat, --out.
    /// </summary>
    /// <param name="args">Mảng tham số dòng lệnh.</param>
    /// <returns>Tùy chọn đã phân tích.</returns>
    /// <exception cref="ArgumentException">Khi tham số không hợp lệ.</exception>
    public static EvalOptions Parse(string[] args)
    {
        string? category = null;
        string? caseId = null;
        var repeat = 1;
        var outputDirectory = ResolveDefaultOutputDirectory();

        for (var index = 0; index < args.Length; index++)
        {
            var name = args[index];
            string ReadValue()
            {
                if (index + 1 >= args.Length)
                {
                    throw new ArgumentException($"Thiếu giá trị cho tham số {name}.");
                }

                return args[++index];
            }

            switch (name)
            {
                case "--category": category = ReadValue(); break;
                case "--case": caseId = ReadValue(); break;
                case "--out": outputDirectory = ReadValue(); break;
                case "--repeat":
                    if (!int.TryParse(ReadValue(), out repeat) || repeat < 1)
                    {
                        throw new ArgumentException("--repeat phải là số nguyên >= 1.");
                    }

                    break;
                default:
                    throw new ArgumentException($"Tham số không hợp lệ: {name}. Hỗ trợ: --category, --case, --repeat, --out.");
            }
        }

        return new EvalOptions(category, caseId, repeat, outputDirectory, Path.Combine(AppContext.BaseDirectory, "cases"));
    }

    /// <summary>
    /// Xác định thư mục mặc định lưu kết quả eval: ưu tiên <c>eval-results</c> bên trong project <c>TourAgent.Evals</c>.
    /// </summary>
    /// <returns>Đường dẫn tuyệt đối tới thư mục <c>eval-results</c>.</returns>
    private static string ResolveDefaultOutputDirectory()
    {
        var projectDirectory = FindEvalsProjectDirectory();
        return Path.Combine(projectDirectory ?? AppContext.BaseDirectory, "eval-results");
    }

    /// <summary>
    /// Dò tìm thư mục gốc của project <c>TourAgent.Evals</c> (chứa file <c>TourAgent.Evals.csproj</c>).
    /// </summary>
    /// <returns>Đường dẫn thư mục project nếu tìm thấy, ngược lại trả về null.</returns>
    private static string? FindEvalsProjectDirectory()
    {
        // Ưu tiên đi ngược từ thư mục thực thi (bin/Debug/net10.0) lên để tìm TourAgent.Evals.csproj.
        var current = new DirectoryInfo(AppContext.BaseDirectory);
        for (var depth = 0; depth < 6 && current is not null; depth++, current = current.Parent)
        {
            if (File.Exists(Path.Combine(current.FullName, "TourAgent.Evals.csproj")))
            {
                return current.FullName;
            }
        }

        // Dự phòng: tìm từ thư mục làm việc hiện tại (khi chạy từ root repo hoặc thư mục backend).
        var candidateRelativePaths = new[]
        {
            "TourAgent.Evals.csproj",
            Path.Combine("tests", "TourAgent.Evals", "TourAgent.Evals.csproj"),
            Path.Combine("dotnet-backend-core-main", "tests", "TourAgent.Evals", "TourAgent.Evals.csproj")
        };

        var workingDirectory = Directory.GetCurrentDirectory();
        foreach (var relativePath in candidateRelativePaths)
        {
            var fullPath = Path.Combine(workingDirectory, relativePath);
            if (File.Exists(fullPath))
            {
                return Path.GetDirectoryName(fullPath);
            }
        }

        return null;
    }
}
