using AventStack.ExtentReports;
using AventStack.ExtentReports.Reporter;
using AventStack.ExtentReports.Reporter.Config;
using AventStack.ExtentReports.MarkupUtils;
using log4net;
using Microsoft.Extensions.Configuration;
using Microsoft.Playwright;
using NUnit.Framework;
using NUnit.Framework.Interfaces;
using System;
using System.IO;
using System.Threading.Tasks;

namespace PageObjectModelPW.testcases
{
    internal class BaseTest
    {
        protected IPlaywright playwright;
        private static ExtentReports extent;
        public static ExtentTest test;

        private static readonly ILog log = LogManager.GetLogger(typeof(BaseTest));
        protected IConfiguration configuration;
        private static string fileName;

        private static string ProjectRootPath => 
            Directory.GetParent(AppContext.BaseDirectory).Parent.Parent.Parent.FullName;

        [OneTimeSetUp]
        public void OneTimeSetup()
        {
            log.Info("Test Execution Started !!!");

            string resourcesPath = Path.Combine(ProjectRootPath, "resources");

            configuration = new ConfigurationBuilder()
                .SetBasePath(resourcesPath)
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .Build();

            DateTime currentTime = DateTime.Now;
            string generatedFileName = "Extent_" + currentTime.ToString("yyyy-MM-dd_HH-mm-ss") + ".html";
            extent = CreateInstance(generatedFileName);
        }

        public static ExtentReports CreateInstance(string fileName)
        {
            string reportPath = Path.Combine(ProjectRootPath, "reports", fileName);

            var htmlReporter = new ExtentSparkReporter(reportPath);
            htmlReporter.Config.Theme = Theme.Standard;
            htmlReporter.Config.DocumentTitle = "Way2Automation Test Suite";
            htmlReporter.Config.ReportName = "Automation Test Results";
            htmlReporter.Config.Encoding = "utf-8";

            extent = new ExtentReports();
            extent.AttachReporter(htmlReporter);

            extent.AddSystemInfo("Automation Tester", "Rahul Arora");
            extent.AddSystemInfo("Organization", "Way2Automation");
            extent.AddSystemInfo("Build No: ", "W2A-1234");

            return extent;
        }

        [OneTimeTearDown]
        public void OneTimeTearDown()
        {
            extent?.Flush();
            log.Info("Test Execution completed !!!");
        }

        [SetUp]
        public async Task BeforeEachTest()
        {
            test = extent.CreateTest($"{TestContext.CurrentContext.Test.ClassName} - {TestContext.CurrentContext.Test.Name}");
            playwright = await Playwright.CreateAsync();
        }

        public static async Task CaptureScreenshot(IPage page)
        {
            DateTime currentTime = DateTime.Now;
            fileName = currentTime.ToString("yyyy-MM-dd_HH-mm-ss") + ".jpg";

            string screenshotPath = Path.Combine(ProjectRootPath, "reports", fileName);

            await page.ScreenshotAsync(new PageScreenshotOptions { Path = screenshotPath });

            Console.WriteLine("File name is : " + fileName);
            test.Fail("<b><font color=red> Screenshot of failure </font></b><br>", 
                MediaEntityBuilder.CreateScreenCaptureFromPath(screenshotPath).Build());
        }

        [TearDown]
        public void AfterEachTest()
        {
            var testStatus = TestContext.CurrentContext.Result.Outcome.Status;
            string message = TestContext.CurrentContext.Result.Message;
            string screenshotPath = Path.Combine(ProjectRootPath, "reports", fileName ?? "");

            switch (testStatus)
            {
                case TestStatus.Passed:
                    test.Pass("Test Passed");
                    IMarkup markup = MarkupHelper.CreateLabel("PASS", ExtentColor.Green);
                    test.Pass(markup);
                    break;

                case TestStatus.Skipped:
                    test.Skip($"Test Skipped: {message}");
                    markup = MarkupHelper.CreateLabel("SKIP", ExtentColor.Amber);
                    test.Skip(markup);
                    break;

                case TestStatus.Failed:
                    test.Fail($"Test Failed: {message}");
                    if (!string.IsNullOrEmpty(fileName))
                    {
                        test.Fail("<b><font color=red> Screenshot of failure </font></b><br>", 
                            MediaEntityBuilder.CreateScreenCaptureFromPath(screenshotPath).Build());
                    }
                    markup = MarkupHelper.CreateLabel("FAIL", ExtentColor.Red);
                    test.Fail(markup);
                    break;
            }

            playwright?.Dispose();
        }

        protected async Task<(IBrowser, IPage)> CreateBrowserAndPage(IPlaywright playwrightInstance, string browserType, BrowserTypeLaunchOptions launchOptions = null)
        {
            IBrowser browser;
            if (browserType.Equals("chrome", StringComparison.OrdinalIgnoreCase))
            {
                browser = await playwrightInstance.Chromium.LaunchAsync(launchOptions);
            }
            else if (browserType.Equals("firefox", StringComparison.OrdinalIgnoreCase))
            {
                browser = await playwrightInstance.Firefox.LaunchAsync(launchOptions);
            }
            else
            {
                Assert.Fail("Invalid browser type : " + browserType);
                return (null, null);
            }

            IPage page = await browser.NewPageAsync();
            await page.SetViewportSizeAsync(1920, 1080);
            await page.GotoAsync(configuration["Appsettings:testsiteurl"]);

            return (browser, page);
        }
    }
}