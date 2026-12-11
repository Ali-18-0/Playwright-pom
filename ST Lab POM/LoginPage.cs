// Student ID: FA23-BSCS-0084
using Microsoft.Playwright;

namespace ST_Lab_POM
{
    public class LoginPage
    {
        private readonly IPage _page;
        private readonly ILocator _username;
        private readonly ILocator _password;
        private readonly ILocator _loginButton;

        public LoginPage(IPage page)
        {
            _page = page;
            _username = _page.Locator(LocatorClass.UserName);
            _password = _page.Locator(LocatorClass.Password);
            _loginButton = _page.Locator(LocatorClass.LoginButton);
        }

        public async Task NavigateToURL()
        {
            await _page.GotoAsync(TestData.Get("url"));
        }

        public async Task ValidLogin()
        {
            await _username.FillAsync(TestData.Get("username"));
            await _password.FillAsync(TestData.Get("password"));
            await _loginButton.ClickAsync();

            Assert.That(
                await _page.InnerTextAsync(LocatorClass.ExpectedProductText),
                Is.EqualTo(TestData.Get("producttext")));

            await _page.ScreenshotAsync(new PageScreenshotOptions
            {
                Path = "SuccessfulLogin.png",
                FullPage = true
            });
        }

        public async Task InValidLogin()
        {
            await _username.FillAsync(TestData.Get("username"));
            await _password.FillAsync(TestData.Get("invalidpassword"));
            await _loginButton.ClickAsync();

            Assert.That(
                await _page.InnerTextAsync(LocatorClass.ExpectedInvalidMessageText),
                Does.Contain(TestData.Get("invaliderrormessage")));

            await _page.ScreenshotAsync(new PageScreenshotOptions
            {
                Path = "InvalidLogin.png",
                FullPage = true
            });
        }

        public async Task VerifyProducts()
        {
            Assert.That(
                await _page.InnerTextAsync(LocatorClass.ExpectedProductText),
                Is.EqualTo(TestData.Get("producttext")));

            await _page.ScreenshotAsync(new PageScreenshotOptions
            {
                Path = "ProductsPage.png",
                FullPage = true
            });
        }
    }
}
