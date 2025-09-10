using System;

public class AppInfo
{
    // Constant - fixed compile-time value
    public const string APP_NAME = "GBPPortal";

    // Readonly - fixed at runtime via constructor
    public readonly DateTime initTime;

    public AppInfo(DateTime startTime)
    {
        initTime = startTime; // Assigned once during object creation
    }

    public void DisplayInfo()
    {
        Console.WriteLine($"\nFinal Stored Information:");
        Console.WriteLine($"AppName: {APP_NAME}");
        Console.WriteLine($"Started At: {initTime:MM/dd/yyyy hh:mm tt}");
    }
}
