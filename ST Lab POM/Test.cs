// Student ID: FA23-BSCS-0084
using Microsoft.Playwright;

namespace ST_Lab_POM
{
    public class LoginTests
    {
        private IPlaywright _playwright = null!;
        private IBrowser _browser = null!;
        private IPage _page = null!;

        [SetUp]
        public async Task SetUp()
        {
            _playwright = await Playwright.CreateAsync();
            _browser = await _playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
            {
                Headless = false,
                SlowMo = 300
            });
            _page = await _browser.NewPageAsync();
        }

        [TearDown]
        public async Task TearDown()
        {
            await _browser.CloseAsync();
            _playwright.Dispose();
        }

        [Test]
        public async Task Test01_ValidLogin()
        {
            var loginPage = new LoginPage(_page);
            await loginPage.NavigateToURL();
            await loginPage.ValidLogin();
        }

        [Test]
        public async Task Test02_InvalidLogin()
        {
            var loginPage = new LoginPage(_page);
            await loginPage.NavigateToURL();
            await loginPage.InValidLogin();
        }

        [Test]
        public async Task Test03_FullPurchaseFlow()
        {
            var loginPage = new LoginPage(_page);
            await loginPage.NavigateToURL();
            await loginPage.ValidLogin();
            await loginPage.VerifyProducts();

            var products = new product(_page);
            await products.AddProducts();
            await products.Checkout();

            var shipment = new Shipment(_page);
            await shipment.FillShipmentDetails();
            await shipment.FinishOrder();
        }
    }
}
