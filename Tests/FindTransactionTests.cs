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
    public class FindTransactionTests
    {
        private IWebDriver driver;
        private LoginPage loginPage;
        private FindTransactionPage findTransactionPage;
        private ExcelHelper excelHelper;
        private WebDriverWait wait;

        // Thông tin tài khoản đăng nhập cố định
        private readonly string USERNAME = "ThizKi3u";
        private readonly string PASSWORD = "19032022";

        private readonly string findJsonPath = Path.Combine(
            AppDomain.CurrentDomain.BaseDirectory, "TestData", "findTransactionUsers.json");

        private readonly string excelPath = @"D:\BDCLPM_TH\DOAN\Testcase.xlsx";

        [SetUp]
        public void Setup()
        {
            driver = DriverFactory.InitDriver();
            loginPage = new LoginPage(driver);
            findTransactionPage = new FindTransactionPage(driver);
            excelHelper = new ExcelHelper();

            // Mở Excel và chọn sheet Tìm giao dịch
            excelHelper.OpenExcel(excelPath);
            excelHelper.SetSheet("TestCase-Tìm giao dịch");

            wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
        }

        [Test]
        public void RunFindTransactionTestsFromJson()
        {
            // 1. Đọc dữ liệu từ file JSON
            var testData = JsonDataReader.ReadTestData<FindTransactionData>(findJsonPath);

            int currentRow = 6; // Dòng bắt đầu ghi kết quả trong Excel

            foreach (var data in testData)
            {
                Console.WriteLine($"--- Đang thực thi: {data.testcase} ---");

                string status = "FAIL";
                string actualResult = "";
                string screenshotPath = "";

                try
                {
                    // 2. QUAN TRỌNG: Đăng xuất và xóa Cookie để làm mới trạng thái cho mỗi Case
                    driver.Navigate().GoToUrl("https://parabank.parasoft.com/parabank/logout.htm");
                    driver.Manage().Cookies.DeleteAllCookies();

                    // 3. Truy cập trang chủ và LOGIN
                    driver.Navigate().GoToUrl("https://parabank.parasoft.com/parabank/index.htm");
                    loginPage.Login(USERNAME, PASSWORD);

                    // Đợi hệ thống đăng nhập xong
                    wait.Until(d => d.PageSource.Contains("Accounts Overview"));

                    // 4. Mở trang Tìm kiếm giao dịch
                    findTransactionPage.OpenPage();
                    wait.Until(d => d.PageSource.Contains("Find Transactions"));

                    bool result = false;

                    // 5. Thực hiện tìm kiếm theo loại hành động trong JSON
                    switch (data.action)
                    {
                        case "search_by_id":
                            findTransactionPage.FindByTransactionId(data.transactionId);
                            break;

                        case "search_by_date":
                            findTransactionPage.FindByDate(data.date);
                            break;

                        case "search_by_date_range":
                            findTransactionPage.FindByDateRange(data.fromDate, data.toDate);
                            break;

                        case "search_by_amount":
                            findTransactionPage.FindByAmount(data.amount);
                            break;

                        case "empty_search":
                            findTransactionPage.ClickFind();
                            break;

                        default:
                            actualResult = "Hành động không xác định: " + data.action;
                            break;
                    }

                    // 6. Kiểm tra bảng kết quả có hiển thị không
                    result = findTransactionPage.IsResultDisplayed();

                    actualResult = result ? "Tìm thấy giao dịch" : "Không tìm thấy";

                    // So sánh kết quả thực tế với mong đợi (Expected) trong JSON
                    status = (result == data.expected) ? "PASS" : "FAIL";
                }
                catch (Exception ex)
                {
                    actualResult = "Lỗi hệ thống: " + ex.Message;
                    status = "FAIL";
                }
                finally
                {
                    // 7. Chụp ảnh minh họa nếu FAIL
                    if (status == "FAIL")
                    {
                        screenshotPath = ScreenshotHelper.Capture(driver);
                    }
                    else
                    {
                        screenshotPath = "PASS - Không cần ảnh";
                    }

                    // 8. Ghi kết quả vào Excel (Cột L, M, N)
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