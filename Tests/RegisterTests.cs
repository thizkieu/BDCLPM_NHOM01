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
    public class RegisterTests
    {
        private IWebDriver driver;
        private RegisterPage registerPage;
        private ExcelHelper excelHelper;
        private WebDriverWait wait;

        private readonly string jsonPath = Path.Combine(
            AppDomain.CurrentDomain.BaseDirectory,
            "TestData",
            "registerUsers.json"
        );

        private readonly string excelPath = @"D:\BDCLPM_TH\DOAN\Testcase.xlsx";

        [SetUp]
        public void Setup()
        {
            driver = DriverFactory.InitDriver();
            registerPage = new RegisterPage(driver);
            excelHelper = new ExcelHelper();

            excelHelper.OpenExcel(excelPath);
            excelHelper.SetSheet("TestCase-Đăng ký");

            wait = new WebDriverWait(driver, TimeSpan.FromSeconds(5));
        }

        [Test]
        public void RunRegisterTestsFromJson()
        {
            List<RegisterData> testDataList =
                JsonDataReader.ReadTestData<RegisterData>(jsonPath);

            int currentRow = 6;

            foreach (var user in testDataList)
            {
                string status = "FAIL";
                string actualResult = "";
                string screenshotPath = "";

                try
                {
                    // Reset session
                    driver.Navigate().GoToUrl("https://parabank.parasoft.com/parabank/logout.htm");
                    driver.Manage().Cookies.DeleteAllCookies();

                    driver.Navigate().GoToUrl("https://parabank.parasoft.com/parabank/register.htm");

                    // 👉 TC01 phải PASS → tạo username unique
                    string finalUsername = user.username;
                    if (currentRow == 6) // TC01
                    {
                        finalUsername = user.username + DateTime.Now.Ticks.ToString().Substring(10);
                    }

                    // Thực hiện register
                    registerPage.Register(
                        user.firstName,
                        user.lastName,
                        user.address,
                        user.city,
                        user.state,
                        user.zipCode,
                        user.phone,
                        user.ssn,
                        finalUsername,
                        user.password,
                        user.confirmPassword
                    );

                    bool isSuccess = CheckRegisterSuccess();

                    actualResult = isSuccess ? "Register Success" : "Register Fail";

                    // 👉 LOGIC THEO EXCEL
                    status = isSuccess ? "PASS" : "FAIL";
                }
                catch (Exception ex)
                {
                    actualResult = "System Error: " + ex.Message;
                    status = "FAIL";
                }
                finally
                {
                    // 👉 FAIL → luôn có screenshot
                    if (status == "FAIL")
                    {
                        try
                        {
                            screenshotPath = ScreenshotHelper.Capture(driver);
                        }
                        catch
                        {
                            screenshotPath = "Screenshot Error";
                        }
                    }
                    else
                    {
                        screenshotPath = "PASS - No Screenshot";
                    }

                    ExcelHelper.WriteResult(currentRow, actualResult, status, screenshotPath);

                    currentRow += 12;
                }
            }
        }

        private bool CheckRegisterSuccess()
        {
            try
            {
                return wait.Until(d =>
                    d.PageSource.Contains("Your account was created successfully")
                );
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
                Console.WriteLine("Lỗi Excel: " + ex.Message);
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
                Console.WriteLine("Lỗi driver: " + ex.Message);
            }
        }
    }
}