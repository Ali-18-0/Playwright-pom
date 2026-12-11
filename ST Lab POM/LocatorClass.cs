// Student ID: FA23-BSCS-0084
namespace ST_Lab_POM
{
    public static class LocatorClass
    {
        // Login Page Locators
        public const string UserName = "#user-name";
        public const string Password = "#password";
        public const string LoginButton = "#login-button";
        public const string ExpectedProductText = "//span[@class='title']";
        public const string ExpectedInvalidMessageText = "//h3[@data-test='error']";

        // Product / Cart Page Locators
        public const string Product1 = "#add-to-cart-sauce-labs-backpack";
        public const string Product2 = "#add-to-cart-sauce-labs-bike-light";
        public const string Product3 = "#add-to-cart-sauce-labs-bolt-t-shirt";
        public const string CartLink = ".shopping_cart_link";
        public const string CartBadge = "//span[@class='shopping_cart_badge']";
        public const string CheckoutButton = "#checkout";

        // Shipment Page Locators
        public const string FirstName = "#first-name";
        public const string LastName = "#last-name";
        public const string Zipcode = "#postal-code";
        public const string ContinueButton = "#continue";
        public const string OrderNumber = "//div[contains(text(),'SauceCard #31337')]";
        public const string FinishButton = "#finish";
        public const string OrderConfirmation = "//h2[@class='complete-header']";
    }
}
