using System;
using System.Diagnostics;
using System.Text;

class Builderstring
{
   public static void main()
    {
        const int logCount = 500;

        // Using string concatenation
        Stopwatch swString = Stopwatch.StartNew();
        string logsString = string.Empty;
        for (int i = 0; i < logCount; i++)
        {
            logsString += $"Log message {i + 1}\n";
        }
        swString.Stop();

        // Using StringBuilder
        Stopwatch swBuilder = Stopwatch.StartNew();
        StringBuilder logsBuilder = new StringBuilder();
        for (int i = 0; i < logCount; i++)
        {
            logsBuilder.AppendLine($"Log message {i + 1}");
        }
        swBuilder.Stop();

        Console.WriteLine($"String append time: {swString.ElapsedMilliseconds} ms");
        Console.WriteLine($"StringBuilder append time: {swBuilder.ElapsedMilliseconds} ms");

        // Optional: To verify the content lengths are the same
        // Console.WriteLine($"String length: {logsString.Length}");
        // Console.WriteLine($"StringBuilder length: {logsBuilder.Length}");
    }
}
