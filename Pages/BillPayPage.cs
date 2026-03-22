using OpenQA.Selenium;

namespace SeleniumParaBank.Pages
{
    public class BillPayPage
    {
        private IWebDriver driver;

        public BillPayPage(IWebDriver driver)
        {
            this.driver = driver;
        }

        public void OpenBillPay()
        {
            driver.FindElement(By.LinkText("Bill Pay")).Click();
        }

        public void PayBill(
            string name, string address, string city, string state,
            string zip, string phone, string account,
            string verifyAccount, string amount)
        {
            driver.FindElement(By.Name("payee.name")).SendKeys(name);
            driver.FindElement(By.Name("payee.address.street")).SendKeys(address);
            driver.FindElement(By.Name("payee.address.city")).SendKeys(city);
            driver.FindElement(By.Name("payee.address.state")).SendKeys(state);
            driver.FindElement(By.Name("payee.address.zipCode")).SendKeys(zip);
            driver.FindElement(By.Name("payee.phoneNumber")).SendKeys(phone);
            driver.FindElement(By.Name("payee.accountNumber")).SendKeys(account);
            driver.FindElement(By.Name("verifyAccount")).SendKeys(verifyAccount);
            driver.FindElement(By.Name("amount")).SendKeys(amount);

            driver.FindElement(By.XPath("//input[@value='Send Payment']")).Click();
        }

        public bool IsPaymentSuccess()
        {
            return driver.PageSource.Contains("Bill Payment Complete");
        }
    }
}