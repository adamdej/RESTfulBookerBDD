using AventStack.ExtentReports;
using AventStack.ExtentReports.Reporter;

namespace RESTfulBookerBDD.Support
{
    public static class ExtentReport
    {
        public static readonly ExtentReports Instance;

        static ExtentReport()
        {
            var outputDir = Path.Combine(AppContext.BaseDirectory, "TestResults");
            Directory.CreateDirectory(outputDir);
            var spark = new ExtentSparkReporter(Path.Combine(outputDir, "extent-report.html"));
            spark.Config.DocumentTitle = "RESTful Booker Automation";
            Instance = new ExtentReports();
            Instance.AttachReporter(spark);
            Instance.AddSystemInfo("Framework", "Reqnroll + NUnit + RestSharp + Selenium");
        }
    }
}