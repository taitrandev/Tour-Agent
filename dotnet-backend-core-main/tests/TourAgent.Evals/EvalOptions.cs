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
        var outputDirectory = "eval-results";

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
}
