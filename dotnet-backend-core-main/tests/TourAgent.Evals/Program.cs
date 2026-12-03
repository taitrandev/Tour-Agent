using TourAgent.Evals;

// Điểm vào của bộ eval: exit code 0 = tất cả pass, 1 = có case fail, 2 = lỗi cấu hình/hạ tầng.
try
{
    var options = EvalOptions.Parse(args);
    var cases = EvalRunner.LoadCases(options);
    if (cases.Count == 0)
    {
        Console.Error.WriteLine("Không có case nào khớp bộ lọc.");
        return 2;
    }

    Console.WriteLine($"Chạy {cases.Count} case x {options.Repeat} lần...");
    await using var services = EvalHost.Build();

    using var cancellation = new CancellationTokenSource();
    Console.CancelKeyPress += (_, eventArgs) => { eventArgs.Cancel = true; cancellation.Cancel(); };

    var results = await new EvalRunner(services).RunAsync(cases, options.Repeat, cancellation.Token);

    EvalReportWriter.PrintSummary(results);
    Console.WriteLine($"Báo cáo: {EvalReportWriter.WriteJson(results, options.OutputDirectory)}");
    return results.All(r => r.Passed) ? 0 : 1;
}
catch (Exception exception)
{
    Console.Error.WriteLine($"LỖI EVAL: {exception.GetType().Name}: {exception.Message}");
    return 2;
}
