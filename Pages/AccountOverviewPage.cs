using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;

namespace SeleniumParaBank.Pages
{
    public class AccountOverviewPage
    {
        private IWebDriver driver;
        private WebDriverWait wait;

        public AccountOverviewPage(IWebDriver driver)
        {
            this.driver = driver;
            wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
        }

        // ===== LOCATORS =====
        private By accountOverviewLink = By.LinkText("Accounts Overview");
        private By accountTable = By.Id("accountTable");
        private By balanceCell = By.XPath("//td[contains(text(),'$')]");
        private By firstAccountLink = By.CssSelector("#accountTable a");
        private By accountDetailTitle = By.XPath("//h1[contains(text(),'Account Details')]");
        private By loginTitle = By.XPath("//h2[contains(text(),'Customer Login')]");

        // ===== ACTIONS =====

        public void OpenAccountOverview()
        {
            wait.Until(d => d.FindElement(accountOverviewLink)).Click();
        }

        public void ClickFirstAccount()
        {
            wait.Until(d => d.FindElement(firstAccountLink)).Click();
        }

        // ===== VERIFICATIONS =====

        // ✅ FIX lỗi của bạn: đúng tên method test đang gọi
        public bool IsAccountTableDisplayed()
        {
            try
            {
                return wait.Until(d => d.FindElement(accountTable)).Displayed;
            }
            catch
            {
                return false;
            }
        }

        public bool IsBalanceDisplayed()
        {
            try
            {
                return wait.Until(d => d.FindElement(balanceCell)).Displayed;
            }
            catch
            {
                return false;
            }
        }

        public bool IsAccountDetailPage()
        {
            try
            {
                return wait.Until(d => d.FindElement(accountDetailTitle)).Displayed;
            }
            catch
            {
                return false;
            }
        }

        public bool IsCorrectUrl()
        {
            return driver.Url.Contains("overview.htm");
        }

        public bool IsLoginPage()
        {
            try
            {
                return wait.Until(d => d.FindElement(loginTitle)).Displayed;
            }
            catch
            {
                return false;
            }
        }
    }
}