using Microsoft.Playwright;
using NUnit.Framework;
using PageObjectModelPW.pages;
using PageObjectModelPW.utilities;
using System;
using System.IO;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace PageObjectModelPW.testcases
{
    [TestFixture]
    [Parallelizable(ParallelScope.Fixtures)]
    internal class FindNewCarsTest : BaseTest
    {
        [Parallelizable(ParallelScope.Self)]
        [Test, TestCaseSource(nameof(GetTestData)), Category("SMOKE")]
        public async Task FindCarTest(string carbrand, string browserType, string runmode, string carTitle)
        {
            // 1. Guard clause: Skip empty or corrupt trailing rows from Excel gracefully
            if (string.IsNullOrEmpty(runmode) || string.IsNullOrEmpty(carbrand) || string.IsNullOrEmpty(browserType))
            {
                Assert.Ignore("Skipping empty or malformed data row down at the bottom of the Excel sheet.");
                return;
            }

            // 2. Check runmode
            if (runmode.Equals("N", StringComparison.OrdinalIgnoreCase))
            {
                Assert.Ignore("Ignoring the test as the run mode is NO");
                return;
            }

            // 3. Initialize Playwright Browser and Page via BaseTest helper
            using var playwrightInstance = await Playwright.CreateAsync();
            var (browser, page) = await CreateBrowserAndPage(playwrightInstance, browserType, new BrowserTypeLaunchOptions { Headless = false });

            // 4. Test Execution Flow
            HomePage home = new HomePage(page);
            NewCarsPage newCar = await home.FindNewCars();

            try
            {
                CarBase currentCarPage = null;

                // Route to the correct Car Page based on data sheet input
                switch (carbrand.ToLower())
                {
                    case "bmw":
                        currentCarPage = await newCar.GoToBMW();
                        break;
                    case "honda":
                        currentCarPage = await newCar.GoToHonda();
                        break;
                    case "toyota":
                        currentCarPage = await newCar.GoToToyota();
                        break;
                    case "mg":
                        currentCarPage = await newCar.GoToMG();
                        break;
                    default:
                        Assert.Fail($"Car brand '{carbrand}' does not exist in the automation routing switch.");
                        break;
                }

                // Verify the page title matches expected data value
                if (currentCarPage != null)
                {
                    Console.WriteLine("Car title is : " + carTitle);
                    Assert.That(await currentCarPage.GetCarTitle(), Is.EqualTo(carTitle));
                }

                await Task.Delay(2000);
            }
            catch (Exception)
            {
                // Capture failure state visually before throwing
                await CaptureScreenshot(page);
                throw;
            }
            finally
            {
                // Clean up contexts explicitly
                if (page != null) await page.CloseAsync();
                if (browser != null) await browser.CloseAsync();
            }
        }

        public static IEnumerable<TestCaseData> GetTestData()
        {
            // Column collection strictly matching your 'FindCarTest' tab schema (4 columns)
            var columns = new List<string> { "carbrand", "browserType", "runmode", "carTitle" };

            string baseDir = AppContext.BaseDirectory;
            string projectRoot = Directory.GetParent(baseDir).Parent.Parent.Parent.FullName;
            string excelPath = Path.Combine(projectRoot, "resources", "testdata.xlsx");

            return DataUtil.GetTestDataFromExcel(excelPath, "FindCarTest", columns);
        }
    }
}