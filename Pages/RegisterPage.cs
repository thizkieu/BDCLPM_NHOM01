using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;

namespace SeleniumParaBank.Pages
{
    public class RegisterPage
    {
        private IWebDriver driver;
        private WebDriverWait wait;

        public RegisterPage(IWebDriver driver)
        {
            this.driver = driver;
            wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
        }

        public void Register(
            string firstName, string lastName, string address,
            string city, string state, string zip,
            string phone, string ssn,
            string username, string password, string confirm)
        {
            wait.Until(d => d.FindElement(By.Id("customer.firstName")));

            Input("customer.firstName", firstName);
            Input("customer.lastName", lastName);
            Input("customer.address.street", address);
            Input("customer.address.city", city);
            Input("customer.address.state", state);
            Input("customer.address.zipCode", zip);
            Input("customer.phoneNumber", phone);
            Input("customer.ssn", ssn);
            Input("customer.username", username);
            Input("customer.password", password);
            Input("repeatedPassword", confirm);

            driver.FindElement(By.CssSelector("input[value='Register']")).Click();
        }

        private void Input(string id, string value)
        {
            var el = wait.Until(d => d.FindElement(By.Id(id)));
            el.Clear();
            el.SendKeys(value ?? "");
        }

        public bool IsRegisterSuccess()
        {
            return driver.PageSource.Contains("Your account was created successfully");
        }
    }
}