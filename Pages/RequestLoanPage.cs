using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;

namespace SeleniumParaBank.Pages
{
    public class RequestLoanPage
    {
        private IWebDriver driver;
        private WebDriverWait wait;

        public RequestLoanPage(IWebDriver driver)
        {
            this.driver = driver;
            wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
        }

        // ===== LOCATORS =====
        private By loanLink = By.LinkText("Request Loan");
        private By loanAmountInput = By.Id("amount");
        private By downPaymentInput = By.Id("downPayment");
        private By applyButton = By.XPath("//input[@value='Apply Now']");
        private By resultText = By.XPath("//h1[contains(text(),'Loan Request Processed')]");
        private By approvedText = By.XPath("//*[contains(text(),'Approved')]");

        // ===== ACTION =====

        public void OpenPage()
        {
            wait.Until(d => d.FindElement(loanLink)).Click();
        }

        // ✅ thêm để khớp test
        public void EnterLoanAmount(string amount)
        {
            var element = wait.Until(d => d.FindElement(loanAmountInput));
            element.Clear();
            element.SendKeys(amount);
        }

        public void EnterDownPayment(string amount)
        {
            var element = wait.Until(d => d.FindElement(downPaymentInput));
            element.Clear();
            element.SendKeys(amount);
        }

        public void ClickApply()
        {
            wait.Until(d => d.FindElement(applyButton)).Click();
        }

        // (giữ lại nếu bạn muốn dùng cách cũ)
        public void RequestLoan(string loanAmount, string downPayment)
        {
            EnterLoanAmount(loanAmount);
            EnterDownPayment(downPayment);
            ClickApply();
        }

        // ===== VERIFY =====

        public bool IsLoanProcessed()
        {
            try
            {
                return wait.Until(d => d.FindElement(resultText)).Displayed;
            }
            catch
            {
                return false;
            }
        }

        public bool IsLoanApproved()
        {
            try
            {
                return wait.Until(d => d.FindElement(approvedText)).Displayed;
            }
            catch
            {
                return false;
            }
        }

        public bool IsPageDisplayed()
        {
            return driver.Url.Contains("requestloan.htm");
        }

        public bool IsCorrectUrl()
        {
            return driver.Url.Contains("requestloan.htm");
        }
    }
}