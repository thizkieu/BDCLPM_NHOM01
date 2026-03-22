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
    public class LogoutTests
    {
        private IWebDriver driver;
        private LoginPage loginPage;
        private LogoutPage logoutPage;
        private ExcelHelper excelHelper;
        private WebDriverWait wait;

        // Thông tin tài khoản đăng nhập cố định
        private readonly string USERNAME = "ThizKi3u";
        private readonly string PASSWORD = "19032022";

        private readonly string logoutJsonPath = Path.Combine(
            AppDomain.CurrentDomain.BaseDirectory, "TestData", "logoutUsers.json");

        private readonly string excelPath = @"D:\BDCLPM_TH\DOAN\Testcase.xlsx";

        [SetUp]
        public void Setup()
        {
            driver = DriverFactory.InitDriver();
            loginPage = new LoginPage(driver);
            logoutPage = new LogoutPage(driver);
            excelHelper = new ExcelHelper();

            excelHelper.OpenExcel(excelPath);
            excelHelper.SetSheet("TestCase-Đăng xuất");

            wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
        }

        [Test]
        public void RunLogoutTestsFromJson()
        {
            var testData = JsonDataReader.ReadTestData<LogoutData>(logoutJsonPath);

            int currentRow = 6;

            foreach (var data in testData)
            {
                Console.WriteLine($"--- Đang thực thi: {data.testcase} ---");

                string status = "FAIL";
                string actualResult = "";
                string screenshotPath = "";

                try
                {
                    // 1. QUAN TRỌNG: Đăng xuất và xóa sạch Cookie để bắt đầu mỗi Case từ trạng thái "sạch"
                    driver.Navigate().GoToUrl("https://parabank.parasoft.com/parabank/logout.htm");
                    driver.Manage().Cookies.DeleteAllCookies();

                    // 2. Thực hiện LOGIN (Vì muốn test Logout thì trước tiên phải Login thành công)
                    driver.Navigate().GoToUrl("https://parabank.parasoft.com/parabank/index.htm");
                    loginPage.Login(USERNAME, PASSWORD);
                    wait.Until(d => d.PageSource.Contains("Accounts Overview"));

                    bool result = false;

                    // 3. Thực hiện hành động Logout dựa trên kịch bản JSON
                    switch (data.action)
                    {
                        case "logout":
                        case "logout_from_account_overview":
                        case "logout_from_transfer_funds":
                            logoutPage.ClickLogout();
                            // Đợi trang Login xuất hiện lại
                            wait.Until(d => d.PageSource.Contains("Customer Login"));
                            result = logoutPage.IsLoginPage();
                            break;

                        case "logout_redirect_home":
                            logoutPage.ClickLogout();
                            wait.Until(d => d.Url.Contains("index.htm"));
                            result = logoutPage.IsCorrectUrl();
                            break;

                        case "logout_session_remove":
                        case "access_account_overview_after_logout":
                            logoutPage.ClickLogout();
                            // Thử truy cập trang Overview sau khi đã Logout
                            driver.Navigate().GoToUrl("https://parabank.parasoft.com/parabank/overview.htm");
                            result = logoutPage.IsLoginPage(); // Phải bị đá về trang Login
                            break;

                        case "access_transfer_funds_after_logout":
                            logoutPage.ClickLogout();
                            driver.Navigate().GoToUrl("https://parabank.parasoft.com/parabank/transfer.htm");
                            result = logoutPage.IsLoginPage();
                            break;

                        case "browser_back_after_logout":
                            logoutPage.ClickLogout();
                            wait.Until(d => d.PageSource.Contains("Customer Login"));
                            driver.Navigate().Back();
                            // Kiểm tra xem có bị yêu cầu Login lại không (bảo mật tốt là không cho xem lại trang cũ)
                            result = logoutPage.IsLoginPage();
                            break;

                        case "check_logout_button":
                            result = logoutPage.IsLogoutButtonDisplayed();
                            break;

                        case "repeat_logout":
                            logoutPage.ClickLogout();
                            // Click thêm lần nữa khi đã log out (kiểm tra xem có crash app không)
                            driver.Navigate().GoToUrl("https://parabank.parasoft.com/parabank/logout.htm");
                            result = logoutPage.IsLoginPage();
                            break;

                        default:
                            actualResult = "Hành động không xác định: " + data.action;
                            result = false;
                            break;
                    }

                    // 4. Kiểm tra PASS/FAIL dựa trên hàm so sánh linh hoạt
                    status = CheckExpected(result, data.expected) ? "PASS" : "FAIL";
                    actualResult = result ? "Thành công" : "Thất bại";
                }
                catch (Exception ex)
                {
                    actualResult = "Lỗi: " + ex.Message;
                    status = "FAIL";
                }
                finally
                {
                    // 5. Chỉ chụp ảnh khi FAIL để tiết kiệm dung lượng
                    if (status == "FAIL")
                    {
                        screenshotPath = ScreenshotHelper.Capture(driver);
                    }
                    else
                    {
                        screenshotPath = "PASS - Không chụp ảnh";
                    }

                    // 6. Ghi kết quả vào Excel (Cột L, M, N)
                    ExcelHelper.WriteResult(currentRow, actualResult, status, screenshotPath);

                    // Nhảy 3 dòng để khớp với cấu trúc gộp ô của Kiều
                    currentRow += 10;
                }
            }
        }

        // Hàm hỗ trợ kiểm tra kết quả mong đợi từ chuỗi JSON
        private bool CheckExpected(bool result, string expected)
        {
            switch (expected.ToLower())
            {
                case "logout_success":
                case "redirect_home":
                case "session_removed":
                case "require_login":
                case "access_denied":
                case "still_logged_out":
                case "button_clickable":
                    return result == true;

                default:
                    return result == false;
            }
        }

        [TearDown]
        public void TearDown()
        {
            try { excelHelper?.CloseExcel(); } catch { }
            try { driver?.Quit(); driver?.Dispose(); } catch { }
        }
    }
}