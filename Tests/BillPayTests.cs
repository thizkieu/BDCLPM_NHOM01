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
    public class BillPayTests
    {
        private IWebDriver driver;
        private LoginPage loginPage;
        private BillPayPage billPayPage;
        private ExcelHelper excelHelper;
        private WebDriverWait wait;

        // Thông tin tài khoản đăng nhập cố định
        private readonly string USERNAME = "ThizKi3u";
        private readonly string PASSWORD = "19032022";

        private readonly string billPayJsonPath = Path.Combine(
            AppDomain.CurrentDomain.BaseDirectory, "TestData", "billPayUsers.json");

        private readonly string excelPath = @"D:\BDCLPM_TH\DOAN\Testcase.xlsx";

        [SetUp]
        public void Setup()
        {
            driver = DriverFactory.InitDriver();
            loginPage = new LoginPage(driver);
            billPayPage = new BillPayPage(driver);
            excelHelper = new ExcelHelper();

            // Mở file Excel và chọn sheet Thanh toán hóa đơn
            excelHelper.OpenExcel(excelPath);
            excelHelper.SetSheet("TestCase-Thanh toán hóa đơn");

            wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
        }

        [Test]
        public void RunBillPayTestsFromJson()
        {
            // 1. Đọc dữ liệu từ file JSON
            var billData = JsonDataReader.ReadTestData<BillPayData>(billPayJsonPath);

            int currentRow = 6; // Dòng bắt đầu ghi kết quả trong Excel

            foreach (var data in billData)
            {
                Console.WriteLine($"--- Đang thực thi: {data.payeeName} ---");

                string status = "FAIL";
                string actualResult = "";
                string screenshotPath = "";

                try
                {
                    // 2. QUAN TRỌNG: Đăng xuất và xóa Cookie để đảm bảo mỗi lần đều vào được trang Login
                    driver.Navigate().GoToUrl("https://parabank.parasoft.com/parabank/logout.htm");
                    driver.Manage().Cookies.DeleteAllCookies();

                    // 3. Truy cập trang chủ và LOGIN
                    driver.Navigate().GoToUrl("https://parabank.parasoft.com/parabank/index.htm");
                    loginPage.Login(USERNAME, PASSWORD);

                    // Đợi trang chủ tải xong sau khi login
                    wait.Until(d => d.PageSource.Contains("Accounts Overview"));

                    // 4. Mở trang Bill Pay
                    billPayPage.OpenBillPay();

                    // 5. Thực hiện điền thông tin và thanh toán
                    // (Lưu ý: Bạn nên thêm một lệnh wait ngắn ở đây để đảm bảo form Bill Pay đã hiển thị)
                    wait.Until(d => d.PageSource.Contains("Bill Payment Service"));

                    billPayPage.PayBill(
                        data.payeeName, data.address, data.city,
                        data.state, data.zipCode, data.phone,
                        data.account, data.verifyAccount, data.amount
                    );

                    // 6. Kiểm tra kết quả
                    bool result = billPayPage.IsPaymentSuccess();

                    actualResult = result ? "Payment Success" : "Payment Failed";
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
                        screenshotPath = "PASS - Không cần ảnh";
                    }

                    // 8. Ghi kết quả vào Excel (Cột L, M, N)
                    ExcelHelper.WriteResult(currentRow, actualResult, status, screenshotPath);

                    // Nhảy 3 dòng để khớp với cấu trúc gộp ô trong Excel của bạn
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