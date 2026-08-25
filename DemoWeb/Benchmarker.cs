using System.Diagnostics;

namespace DemoWeb;

internal static class Benchmarker
{
    private const int Iterations = 10_000_000;

    public static void Run()
    {
        Console.WriteLine();
        Console.WriteLine("=== C vs C# Benchmark ===");
        Console.WriteLine($"Iterations: {Iterations:N0}");
        Console.WriteLine();

        WarmUp();

        BenchmarkAdd();
        BenchmarkMultiply();

        Console.WriteLine("=========================");
        Console.WriteLine();
    }

    private static void WarmUp()
    {
        _ = ManagedAdd(10);
        _ = NativeMethods.add_loop(10);
        _ = ManagedMultiply(10);
        _ = NativeMethods.multiply_loop(10);
    }

    private static long ManagedAdd(int iterations)
    {
        long result = 0;

        for (var i = 0; i < iterations; i++)
        {
            result += ManagedMath.Add(i, 2);
        }

        return result;
    }

    private static double ManagedMultiply(int iterations)
    {
        double result = 0;

        for (var i = 1; i <= iterations; i++)
        {
            result += ManagedMath.Multiply(i, 1.000001);
        }

        return result;
    }

    private static void BenchmarkAdd()
    {
        var stopwatch = Stopwatch.StartNew();
        var managedResult = ManagedAdd(Iterations);
        stopwatch.Stop();
        var managedMilliseconds = stopwatch.Elapsed.TotalMilliseconds;

        stopwatch.Restart();
        var nativeResult = NativeMethods.add_loop(Iterations);
        stopwatch.Stop();
        var nativeMilliseconds = stopwatch.Elapsed.TotalMilliseconds;

        if (managedResult != nativeResult)
        {
            throw new InvalidOperationException("Add results differ.");
        }

        PrintResults("Add", managedResult, nativeResult, managedMilliseconds, nativeMilliseconds);
    }

    private static void BenchmarkMultiply()
    {
        var stopwatch = Stopwatch.StartNew();
        var managedResult = ManagedMultiply(Iterations);
        stopwatch.Stop();
        var managedMilliseconds = stopwatch.Elapsed.TotalMilliseconds;

        stopwatch.Restart();
        var nativeResult = NativeMethods.multiply_loop(Iterations);
        stopwatch.Stop();
        var nativeMilliseconds = stopwatch.Elapsed.TotalMilliseconds;

        if (Math.Abs(managedResult - nativeResult) > 0.000001)
        {
            throw new InvalidOperationException("Multiply results differ.");
        }

        PrintResults("Multiply", managedResult, nativeResult, managedMilliseconds, nativeMilliseconds);
    }

    private static void PrintResults<T>(
        string operation,
        T managedResult,
        T nativeResult,
        double managedMilliseconds,
        double nativeMilliseconds)
    {
        Console.WriteLine($"--- {operation} ---");
        Console.WriteLine($"C# result: {managedResult}");
        Console.WriteLine($"C# time:   {managedMilliseconds:F3} ms");
        Console.WriteLine($"C result:  {nativeResult}");
        Console.WriteLine($"C time:    {nativeMilliseconds:F3} ms");
        Console.WriteLine($"Ratio C/C#: {nativeMilliseconds / managedMilliseconds:F2}x");
        Console.WriteLine();
    }
}
