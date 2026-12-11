// Student ID: FA23-BSCS-0084
using Microsoft.Playwright;

namespace ST_Lab_POM
{
    public class Shipment
    {
        private readonly IPage _page;
        private readonly ILocator _firstName;
        private readonly ILocator _lastName;
        private readonly ILocator _zipcode;
        private readonly ILocator _continueButton;
        private readonly ILocator _finishButton;

        public Shipment(IPage page)
        {
            _page = page;
            _firstName = _page.Locator(LocatorClass.FirstName);
            _lastName = _page.Locator(LocatorClass.LastName);
            _zipcode = _page.Locator(LocatorClass.Zipcode);
            _continueButton = _page.Locator(LocatorClass.ContinueButton);
            _finishButton = _page.Locator(LocatorClass.FinishButton);
        }

        public async Task FillShipmentDetails()
        {
            await _firstName.FillAsync(TestData.Get("firstname"));
            await _lastName.FillAsync(TestData.Get("lastname"));
            await _zipcode.FillAsync(TestData.Get("zipcode"));
            await _continueButton.ClickAsync();

            // Overview page shows the payment card number
            Assert.That(await _page.Locator(LocatorClass.OrderNumber).IsVisibleAsync(), Is.True);

            await _page.ScreenshotAsync(new PageScreenshotOptions
            {
                Path = "ShipmentDetails.png",
                FullPage = true
            });
        }

        public async Task FinishOrder()
        {
            await _finishButton.ClickAsync();

            Assert.That(
                await _page.InnerTextAsync(LocatorClass.OrderConfirmation),
                Is.EqualTo(TestData.Get("orderconfirmationtext")));

            await _page.ScreenshotAsync(new PageScreenshotOptions
            {
                Path = "OrderConfirmation.png",
                FullPage = true
            });
        }
    }
}
