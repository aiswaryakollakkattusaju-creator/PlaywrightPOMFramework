using Microsoft.Playwright;
using PageObjectModelPW.utilities;

namespace PageObjectModelPW.pages
{
    internal class BasePage
    {
        public IPage page;
        public static CarBase carBase;
        public static KeywordDriven keyword;

        public BasePage(IPage page) 
        {
            this.page = page;
            keyword = new KeywordDriven(page);
            // Instantiated carefully downstream or on demand to avoid infinite loop references
        }
    }
}