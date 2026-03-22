using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace SeleniumParaBank.Pages
{
    public class OpenAccountPage
    {
        private IWebDriver driver;

        public OpenAccountPage(IWebDriver driver)
        {
            this.driver = driver;
        }

        public void OpenPage()
        {
            driver.FindElement(By.LinkText("Open New Account")).Click();
        }

        public void OpenNewAccount(string accountType)
        {
            var typeDropdown = new SelectElement(driver.FindElement(By.Id("type")));
            typeDropdown.SelectByText(accountType);

            driver.FindElement(By.XPath("//input[@value='Open New Account']")).Click();
        }

        public bool IsAccountCreated()
        {
            return driver.PageSource.Contains("Account Opened!");
        }

        public bool IsPageDisplayed()
        {
            return driver.PageSource.Contains("Open New Account");
        }

        public bool IsCorrectUrl()
        {
            return driver.Url.Contains("openaccount.htm");
        }

        public bool IsDropdownDisplayed()
        {
            try
            {
                return driver.FindElement(By.Id("type")).Displayed;
            }
            catch
            {
                return false;
            }
        }

        public bool IsButtonDisplayed()
        {
            try
            {
                return driver.FindElement(By.XPath("//input[@value='Open New Account']")).Displayed;
            }
            catch
            {
                return false;
            }
        }
    }
}