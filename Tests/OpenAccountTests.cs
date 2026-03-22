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
    public class OpenAccountTests
    {
        private IWebDriver driver;
        private LoginPage loginPage;
        private OpenAccountPage openAccountPage;
        private ExcelHelper excelHelper;
        private WebDriverWait wait;

        // Thông tin tài khoản đăng nhập cố định
        private readonly string USERNAME = "ThizKi3u";
        private readonly string PASSWORD = "19032022";

        private readonly string openJsonPath = Path.Combine(
            AppDomain.CurrentDomain.BaseDirectory, "TestData", "openAccountUsers.json");

        private readonly string excelPath = @"D:\BDCLPM_TH\DOAN\Testcase.xlsx";

        [SetUp]
        public void Setup()
        {
            driver = DriverFactory.InitDriver();
            loginPage = new LoginPage(driver);
            openAccountPage = new OpenAccountPage(driver);
            excelHelper = new ExcelHelper();

            // Mở Excel và chuyển sang sheet Mở tài khoản mới
            excelHelper.OpenExcel(excelPath);
            excelHelper.SetSheet("TestCase-Mở tài khoản mới");

            wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
        }

        [Test]
        public void RunOpenAccountTestsFromJson()
        {
            // 1. Đọc dữ liệu từ file JSON
            var testData = JsonDataReader.ReadTestData<OpenAccountData>(openJsonPath);

            int currentRow = 6; // Dòng bắt đầu ghi kết quả trong Excel

            foreach (var data in testData)
            {
                Console.WriteLine($"--- Đang thực thi: {data.testcase} ---");

                string status = "FAIL";
                string actualResult = "";
                string screenshotPath = "";

                try
                {
                    // 2. QUAN TRỌNG: Đăng xuất và xóa Cookie để làm mới trạng thái trước mỗi Case
                    driver.Navigate().GoToUrl("https://parabank.parasoft.com/parabank/logout.htm");
                    driver.Manage().Cookies.DeleteAllCookies();

                    // 3. Truy cập trang chủ và thực hiện LOGIN
                    driver.Navigate().GoToUrl("https://parabank.parasoft.com/parabank/index.htm");
                    loginPage.Login(USERNAME, PASSWORD);

                    // Đợi đăng nhập thành công
                    wait.Until(d => d.PageSource.Contains("Accounts Overview"));

                    // 4. Mở trang Mở tài khoản mới
                    openAccountPage.OpenPage();
                    wait.Until(d => d.PageSource.Contains("Open New Account"));

                    bool result = false;

                    // 5. Thực hiện hành động dựa trên kịch bản JSON
                    switch (data.action)
                    {
                        case "create_account":
                            // Đợi một chút để dropdown tải dữ liệu từ server (nếu cần)
                            System.Threading.Thread.Sleep(1000);
                            openAccountPage.OpenNewAccount(data.accountType);
                            result = openAccountPage.IsAccountCreated();
                            break;

                        case "display_account_number":
                            openAccountPage.OpenNewAccount(data.accountType);
                            // Kiểm tra xem sau khi mở có hiện thông báo thành công không
                            result = driver.PageSource.Contains("Account Opened!");
                            break;

                        case "check_dropdown":
                            result = openAccountPage.IsDropdownDisplayed();
                            break;

                        case "check_button":
                            result = openAccountPage.IsButtonDisplayed();
                            break;

                        case "check_url":
                            result = openAccountPage.IsCorrectUrl();
                            break;

                        case "check_page_load":
                            result = openAccountPage.IsPageDisplayed();
                            break;

                        default:
                            actualResult = "Hành động không xác định: " + data.action;
                            result = false;
                            break;
                    }

                    // 6. Tổng hợp kết quả
                    actualResult = result ? "Thành công" : "Thất bại";
                    status = (result == data.expected) ? "PASS" : "FAIL";
                }
                catch (Exception ex)
                {
                    actualResult = "Lỗi: " + ex.Message;
                    status = "FAIL";
                }
                finally
                {
                    // 7. Chụp ảnh minh họa nếu thất bại
                    if (status == "FAIL")
                    {
                        screenshotPath = ScreenshotHelper.Capture(driver);
                    }
                    else
                    {
                        screenshotPath = "PASS - Không chụp ảnh";
                    }

                    // 8. Ghi vào Excel tại các cột L, M, N (12, 13, 14)
                    ExcelHelper.WriteResult(currentRow, actualResult, status, screenshotPath);

                    // Nhảy 3 dòng để khớp với cấu trúc Excel của bạn
                    currentRow += 3;
                }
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
                driver?.Quit();
                driver?.Dispose();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error disposing WebDriver: " + ex.Message);
            }
        }
    }
}