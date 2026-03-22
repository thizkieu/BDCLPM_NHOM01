using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumParaBank.Pages;
using SeleniumParaBank.Utilities;
using SeleniumParaBankTest.TestData;
using SeleniumParaBankTest.Utilities;
using System;
using System.Collections.Generic;
using System.IO;

namespace SeleniumParaBankTest.Tests
{
    [TestFixture]
    public class LoginTests
    {
        private IWebDriver driver;
        private LoginPage loginPage;
        private ExcelHelper excelHelper;
        private WebDriverWait wait;

        private readonly string jsonPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "TestData", "users.json");
        private readonly string excelPath = @"D:\BDCLPM_TH\DOAN\Testcase.xlsx";

        [SetUp]
        public void Setup()
        {
            driver = DriverFactory.InitDriver();
            loginPage = new LoginPage(driver);
            excelHelper = new ExcelHelper();

            excelHelper.OpenExcel(excelPath);
            excelHelper.SetSheet("TestCase-Đăng nhập");

            wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
        }

        [Test]
        public void RunLoginTestsFromJson()
        {
            List<UserData> testDataList = JsonDataReader.ReadTestData<UserData>(jsonPath);

            int currentRow = 6;

            foreach (var user in testDataList)
            {
                Console.WriteLine($"--- Đang chạy Test cho User: {user.username} ---");

                string status = "FAIL";
                string actualResult = "Error occurred";
                string screenshotPath = "";

                try
                {
                    // Reset trạng thái
                    driver.Navigate().GoToUrl("https://parabank.parasoft.com/parabank/logout.htm");
                    driver.Navigate().GoToUrl("https://parabank.parasoft.com/parabank/index.htm");

                    // Login
                    loginPage.Login(user.username, user.password);

                    // Check kết quả
                    bool isSuccess = CheckLoginSuccess();
                    actualResult = isSuccess ? "Login Success" : "Login Fail";

                    // So sánh expected
                    status = (isSuccess == user.expected) ? "PASS" : "FAIL";
                }
                catch (Exception ex)
                {
                    actualResult = "System Error: " + ex.Message;
                    status = "FAIL";
                }
                finally
                {
                    // ✅ Chỉ chụp ảnh khi FAIL
                    if (status == "FAIL")
                    {
                        screenshotPath = ScreenshotHelper.Capture(driver);
                    }
                    else
                    {
                        screenshotPath = "PASS - No Screenshot";
                    }

                    // Ghi Excel
                    ExcelHelper.WriteResult(currentRow, actualResult, status, screenshotPath);

                    currentRow += 3;
                }
            }
        }

        private bool CheckLoginSuccess()
        {
            try
            {
                return wait.Until(d =>
                    d.PageSource.Contains("Accounts Overview") ||
                    d.PageSource.Contains("Error"));
            }
            catch
            {
                return false;
            }
        }

        [TearDown]
        public void TearDown()
        {
            try
            {
                excelHelper?.CloseExcel();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error closing Excel: " + ex.Message);
            }

            try
            {
                if (driver != null)
                {
                    driver.Quit();
                    driver.Dispose();
                    driver = null;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error disposing WebDriver: " + ex.Message);
            }
        }
    }
}