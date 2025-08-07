using AventStack.ExtentReports;
using AventStack.ExtentReports.Reporter;
using AventStack.ExtentReports.Reporter.Config;

public class MyExtentReport
{
    public static ExtentReports _extentReports;
    public static ExtentTest _feature;
    public static ExtentTest _scenario;

    public static String dir = AppDomain.CurrentDomain.BaseDirectory;
    public static String testResultPath = dir.Replace("bin\\Debug\\net8.0", "TestResults");

    public static void ExtentReportInit()
    {
        // Ensure the directory exists
        if (!Directory.Exists(testResultPath))
        {
            Directory.CreateDirectory(testResultPath);
        }

        var sparkReporter = new ExtentSparkReporter(testResultPath + "\\ExtentReport.html");
        sparkReporter.Config.ReportName = "Automation Status Report";
        sparkReporter.Config.DocumentTitle = "Automation Status Report";
        sparkReporter.Config.Theme = Theme.Standard;

        _extentReports = new ExtentReports();
        _extentReports.AttachReporter(sparkReporter);
        _extentReports.AddSystemInfo("Application", "Youtube");
        _extentReports.AddSystemInfo("Browser", "Chrome");
        _extentReports.AddSystemInfo("OS", "Windows");
    }

    public static void ExtentReportTearDown()
    {
        _extentReports.Flush();
    }
}