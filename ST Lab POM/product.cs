// Student ID: FA23-BSCS-0084
using Microsoft.Playwright;

namespace ST_Lab_POM
{
    public class product
    {
        private readonly IPage _page;
        private readonly ILocator _product2;
        private readonly ILocator _product3;
        private readonly ILocator _cart;
        private readonly ILocator _checkout;

        public product(IPage page)
        {
            _page = page;
            _product2 = _page.Locator(LocatorClass.Product2);
            _product3 = _page.Locator(LocatorClass.Product3);
            _cart = _page.Locator(LocatorClass.CartLink);
            _checkout = _page.Locator(LocatorClass.CheckoutButton);
        }

        public async Task AddProducts()
        {
            await _product2.ClickAsync();
            await _product3.ClickAsync();

            Assert.That(await _page.InnerTextAsync(LocatorClass.CartBadge), Is.EqualTo("2"));

            await _page.ScreenshotAsync(new PageScreenshotOptions
            {
                Path = "ProductsAdded.png",
                FullPage = true
            });
        }

        // Opens the cart and clicks the Checkout button
        public async Task Checkout()
        {
            await _cart.ClickAsync();
            await _checkout.ClickAsync();

            await _page.ScreenshotAsync(new PageScreenshotOptions
            {
                Path = "CheckoutPage.png",
                FullPage = true
            });
        }
    }
}
