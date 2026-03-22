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
    public class RequestLoanTests
    {
        private IWebDriver driver;
        private LoginPage loginPage;
        private RequestLoanPage requestLoanPage;
        private ExcelHelper excelHelper;
        private WebDriverWait wait;

        // Thông tin tài khoản đăng nhập cố định
        private readonly string USERNAME = "ThizKi3u";
        private readonly string PASSWORD = "19032022";

        private readonly string loanJsonPath = Path.Combine(
            AppDomain.CurrentDomain.BaseDirectory, "TestData", "requestLoanUsers.json");

        private readonly string excelPath = @"D:\BDCLPM_TH\DOAN\Testcase.xlsx";

        [SetUp]
        public void Setup()
        {
            driver = DriverFactory.InitDriver();
            loginPage = new LoginPage(driver);
            requestLoanPage = new RequestLoanPage(driver);
            excelHelper = new ExcelHelper();

            // Mở Excel và chọn sheet Yêu cầu vay
            excelHelper.OpenExcel(excelPath);
            excelHelper.SetSheet("TestCase-Yêu cầu vay");

            wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
        }

        [Test]
        public void RunRequestLoanTestsFromJson()
        {
            // 1. Đọc dữ liệu từ file JSON
            var testData = JsonDataReader.ReadTestData<RequestLoanData>(loanJsonPath);

            int currentRow = 6; // Dòng bắt đầu ghi kết quả trong Excel (TC01)

            foreach (var data in testData)
            {
                Console.WriteLine($"--- Đang thực thi Loan Test cho: {data.loanAmount} ---");

                string status = "FAIL";
                string actualResult = "";
                string screenshotPath = "";

                try
                {
                    // 2. QUAN TRỌNG: Đăng xuất và xóa Cookie để làm mới phiên cho mỗi Case
                    driver.Navigate().GoToUrl("https://parabank.parasoft.com/parabank/logout.htm");
                    driver.Manage().Cookies.DeleteAllCookies();

                    // 3. Truy cập trang chủ và LOGIN
                    driver.Navigate().GoToUrl("https://parabank.parasoft.com/parabank/index.htm");
                    loginPage.Login(USERNAME, PASSWORD);

                    // Đợi đăng nhập thành công
                    wait.Until(d => d.PageSource.Contains("Accounts Overview"));

                    // 4. Mở trang Yêu cầu vay
                    requestLoanPage.OpenPage();
                    wait.Until(d => d.PageSource.Contains("Apply for a Loan"));

                    // 5. Thực hiện gửi yêu cầu vay
                    // Lưu ý: RequestLoan cần truyền vào LoanAmount và DownPayment từ JSON
                    requestLoanPage.EnterLoanAmount(data.loanAmount);
                    requestLoanPage.EnterDownPayment(data.downPayment);
                    requestLoanPage.ClickApply();

                    // 6. Kiểm tra kết quả
                    bool result = CheckLoanRequestSuccess();

                    actualResult = result ? "Loan Approved" : "Loan Denied";

                    // So sánh kết quả thực tế với mong đợi trong JSON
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

                    // 8. Ghi kết quả vào Excel (Cột L, M, N tương ứng 11, 12, 13)
                    ExcelHelper.WriteResult(currentRow, actualResult, status, screenshotPath);

                    // Nhảy 3 dòng để khớp với cấu trúc gộp ô trong Excel của bạn
                    currentRow += 4;
                }
            }
        }

        private bool CheckLoanRequestSuccess()
        {
            try
            {
                // ParaBank hiển thị "Loan Request Processed" khi hoàn tất
                // Và trạng thái "Approved" nếu khoản vay được chấp nhận
                return wait.Until(d =>
                    d.PageSource.Contains("Loan Request Processed") ||
                    d.PageSource.Contains("error")
                ) && driver.PageSource.Contains("Approved");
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