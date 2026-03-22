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
    public class UpdateProfileTests
    {
        private IWebDriver driver;
        private LoginPage loginPage;
        private UpdateProfilePage updateProfilePage;
        private ExcelHelper excelHelper;
        private WebDriverWait wait;

        // Thông tin tài khoản đăng nhập cố định
        private readonly string USERNAME = "ThizKi3u";
        private readonly string PASSWORD = "19032022";

        private readonly string jsonPath = Path.Combine(
            AppDomain.CurrentDomain.BaseDirectory, "TestData", "updateProfileUsers.json");

        private readonly string excelPath = @"D:\BDCLPM_TH\DOAN\Testcase.xlsx";

        [SetUp]
        public void Setup()
        {
            driver = DriverFactory.InitDriver();
            loginPage = new LoginPage(driver);
            updateProfilePage = new UpdateProfilePage(driver);
            excelHelper = new ExcelHelper();

            // Mở Excel và chọn đúng sheet Cập nhật thông tin
            excelHelper.OpenExcel(excelPath);
            excelHelper.SetSheet("TestCase-Cập nhật thông tin");

            wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
        }

        [Test]
        public void RunUpdateProfileTestsFromJson()
        {
            // 1. Đọc dữ liệu từ file JSON
            var testDataList = JsonDataReader.ReadTestData<UpdateProfileData>(jsonPath);

            int currentRow = 6; // Dòng bắt đầu ghi kết quả trong Excel (TC01)

            foreach (var user in testDataList)
            {
                Console.WriteLine($"--- Đang thực thi Update Profile: {user.firstName} {user.lastName} ---");

                string status = "FAIL";
                string actualResult = "";
                string screenshotPath = "";

                try
                {
                    // 2. QUAN TRỌNG: Làm mới phiên làm việc (Logout & Clear Cookies)
                    driver.Navigate().GoToUrl("https://parabank.parasoft.com/parabank/logout.htm");
                    driver.Manage().Cookies.DeleteAllCookies();

                    // 3. Đăng nhập để vào trang quản lý
                    driver.Navigate().GoToUrl("https://parabank.parasoft.com/parabank/index.htm");
                    loginPage.Login(USERNAME, PASSWORD);
                    wait.Until(d => d.PageSource.Contains("Accounts Overview"));

                    // 4. Mở trang cập nhật thông tin
                    updateProfilePage.OpenPage();
                    wait.Until(d => d.PageSource.Contains("Update Profile"));

                    // 5. Điền form với dữ liệu từ JSON
                    updateProfilePage.FillForm(
                        user.firstName,
                        user.lastName,
                        user.address,
                        user.city,
                        user.state,
                        user.zipCode,
                        user.phone
                    );

                    // 6. Thực hiện cập nhật
                    updateProfilePage.ClickUpdate();

                    // 7. Kiểm tra kết quả thành công
                    bool result = CheckUpdateSuccess();

                    actualResult = result ? "Profile Updated" : "Update Failed";

                    // So sánh kết quả thực tế với mong đợi trong JSON
                    status = (result == user.expected) ? "PASS" : "FAIL";
                }
                catch (Exception ex)
                {
                    actualResult = "Lỗi hệ thống: " + ex.Message;
                    status = "FAIL";
                }
                finally
                {
                    // 8. Chụp ảnh minh họa nếu thất bại (FAIL)
                    if (status == "FAIL")
                    {
                        screenshotPath = ScreenshotHelper.Capture(driver);
                    }
                    else
                    {
                        screenshotPath = "PASS - Không cần ảnh";
                    }

                    // 9. Ghi kết quả vào Excel tại cột L, M, N (11, 12, 13 trong code)
                    ExcelHelper.WriteResult(currentRow, actualResult, status, screenshotPath);

                    // Nhảy 3 dòng để khớp với cấu trúc gộp ô của bạn
                    currentRow += 3;
                }
            }
        }

        private bool CheckUpdateSuccess()
        {
            try
            {
                // Đợi thông báo thành công hoặc lỗi xuất hiện
                wait.Until(d =>
                    d.PageSource.Contains("Profile Updated") ||
                    d.PageSource.Contains("is required")
                );

                return driver.PageSource.Contains("Profile Updated");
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