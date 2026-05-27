using Microsoft.Playwright;
using System;
using System.Threading.Tasks;

namespace PageObjectModelPW.pages
{
    internal class CarBase : BasePage
    {
        public CarBase(IPage page) : base(page)
        {
        }

        public async Task<string> GetCarTitle()
        {
            return await keyword.GetText("CarBase", "cartitle");
        }

        public async Task GetCarNameAndPrices()
        {
            await Task.Delay(3000);
            var pricingLocator = page.Locator("//div/div/div[3]/div/span/span[1]");
            var headingLocator = page.Locator("//div/div/div/div/a/h3");
            
            int count = await pricingLocator.CountAsync();

            for (int i = 0; i < count; i++)
            {
                string name = await headingLocator.Nth(i).InnerTextAsync();
                string price = await pricingLocator.Nth(i).InnerTextAsync();
                Console.WriteLine($"{name}-----price is : {price}");
            }
        }
    }
}