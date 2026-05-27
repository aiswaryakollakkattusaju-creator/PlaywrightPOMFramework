using Microsoft.Playwright;
using System.Threading.Tasks;

namespace PageObjectModelPW.pages
{
    internal class NewCarsPage : BasePage
    {
        public NewCarsPage(IPage page) : base(page)
        {
        }

        public async Task<ToyotaCarsPage> GoToToyota()
        {
            await keyword.Click("NewCarsPage", "toyotacar");
            return new ToyotaCarsPage(page);
        }

        public async Task<BMWCarsPage> GoToBMW()
        {
            await keyword.Click("NewCarsPage", "bmwcar");
            return new BMWCarsPage(page);
        }

        public async Task<HondaCarsPage> GoToHonda()
        {
            await keyword.Click("NewCarsPage", "hondacar");
            return new HondaCarsPage(page);
        }

        public async Task<MGCarsPage> GoToMG()
        {
            await keyword.Click("NewCarsPage", "mgcar");
            return new MGCarsPage(page);
        }
    }
}