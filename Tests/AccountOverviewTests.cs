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
    public class AccountOverviewTests
    {
        private IWebDriver driver;
        private LoginPage loginPage;
        private AccountOverviewPage accountOverviewPage;
        private ExcelHelper excelHelper;
        private WebDriverWait wait;

        // Thông tin tài khoản đăng nhập cố định
        private readonly string USERNAME = "ThizKi3u";
        private readonly string PASSWORD = "19032022";

        private readonly string accountJsonPath = Path.Combine(
            AppDomain.CurrentDomain.BaseDirectory,
            "TestData",
            "accountOverviewUsers.json");

        private readonly string excelPath = @"D:\BDCLPM_TH\DOAN\Testcase.xlsx";

        [SetUp]
        public void Setup()
        {
            driver = DriverFactory.InitDriver();

            loginPage = new LoginPage(driver);
            accountOverviewPage = new AccountOverviewPage(driver);
            excelHelper = new ExcelHelper();

            // Mở file Excel và chuyển sang sheet Account Overview
            excelHelper.OpenExcel(excelPath);
            excelHelper.SetSheet("TestCase-Account Overview");

            wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
        }

        [Test]
        public void RunAccountOverviewTestsFromJson()
        {
            // 1. Đọc dữ liệu từ file JSON
            List<AccountOverviewData> testDataList =
                JsonDataReader.ReadTestData<AccountOverviewData>(accountJsonPath);

            int currentRow = 6; // Dòng bắt đầu trong Excel (TC01)

            foreach (var test in testDataList)
            {
                Console.WriteLine($"--- Đang thực thi: {test.testcase} ---");

                string status = "FAIL";
                string actualResult = "";
                string screenshotPath = "";

                try
                {
                    // 2. QUAN TRỌNG: Đăng xuất và xóa Cookie để làm mới phiên làm việc cho từng Case
                    driver.Navigate().GoToUrl("https://parabank.parasoft.com/parabank/logout.htm");
                    driver.Manage().Cookies.DeleteAllCookies();

                    driver.Navigate().GoToUrl("https://parabank.parasoft.com/parabank/index.htm");

                    // 3. Thực hiện đăng nhập (ngoại trừ trường hợp kiểm tra truy cập trái phép)
                    if (test.action != "access_without_login")
                    {
                        loginPage.Login(USERNAME, PASSWORD);
                        wait.Until(d => d.PageSource.Contains("Accounts Overview"));
                    }

                    bool result = false;

                    // 4. Kiểm tra từng hành động cụ thể dựa trên JSON
                    switch (test.action)
                    {
                        case "open_account_overview":
                            accountOverviewPage.OpenAccountOverview();
                            result = accountOverviewPage.IsAccountTableDisplayed();
                            actualResult = result ? "Hiển thị danh sách tài khoản" : "Không hiển thị bảng";
                            break;

                        case "check_balance_display":
                            result = accountOverviewPage.IsBalanceDisplayed();
                            actualResult = result ? "Hiển thị số dư chính xác" : "Thiếu thông tin số dư";
                            break;

                        case "open_account_detail":
                            accountOverviewPage.ClickFirstAccount();
                            result = accountOverviewPage.IsAccountDetailPage();
                            actualResult = result ? "Vào trang chi tiết thành công" : "Lỗi chuyển hướng chi tiết";
                            break;

                        case "check_account_overview_url":
                            result = accountOverviewPage.IsCorrectUrl();
                            actualResult = result ? "URL chính xác" : "URL sai định dạng";
                            break;

                        case "access_without_login":
                            // Thử truy cập trực tiếp link Overview khi chưa login
                            driver.Navigate().GoToUrl("https://parabank.parasoft.com/parabank/overview.htm");
                            result = accountOverviewPage.IsLoginPage(); // Phải bị đẩy về trang Login
                            actualResult = result ? "Bị từ chối truy cập (Đúng)" : "Lỗi bảo mật: Truy cập được khi chưa login";
                            break;

                        default:
                            actualResult = "Hành động không xác định: " + test.action;
                            result = false;
                            break;
                    }

                    // 5. So sánh kết quả thực tế với mong đợi
                    status = (result == test.expected) ? "PASS" : "FAIL";
                }
                catch (Exception ex)
                {
                    actualResult = "Lỗi hệ thống: " + ex.Message;
                    status = "FAIL";
                }
                finally
                {
                    // 6. Chụp ảnh minh họa nếu thất bại
                    if (status == "FAIL")
                    {
                        screenshotPath = ScreenshotHelper.Capture(driver);
                    }
                    else
                    {
                        screenshotPath = "PASS - Không cần ảnh";
                    }

                    // 7. Ghi kết quả vào Excel (Cột L, M, N)
                    ExcelHelper.WriteResult(currentRow, actualResult, status, screenshotPath);

                    // Nhảy 3 dòng để khớp với cấu trúc gộp ô trong Excel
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
                Console.WriteLine("Lỗi đóng Excel: " + ex.Message);
            }

            try
            {
                driver?.Quit();
                driver?.Dispose();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi tắt trình duyệt: " + ex.Message);
            }
        }
    }
}