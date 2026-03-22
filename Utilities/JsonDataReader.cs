using Newtonsoft.Json;
using SeleniumParaBankTest.TestData;
using System;
using System.Collections.Generic;
using System.IO;

namespace SeleniumParaBank.Utilities
{
    public class JsonDataReader
    {
        // ================= PATH =================
        private static string GetPath(string fileName)
        {
            return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "TestData", fileName);
        }

        // ================= GENERIC READ (DÙNG CHUNG) =================
        private static List<T> ReadJson<T>(string fileName)
        {
            try
            {
                string path = GetPath(fileName);

                if (!File.Exists(path))
                {
                    Console.WriteLine($"❌ Không tìm thấy file: {path}");
                    return new List<T>();
                }

                Console.WriteLine($"📂 Đang đọc file: {fileName}");

                string json = File.ReadAllText(path);

                var data = JsonConvert.DeserializeObject<List<T>>(json);

                if (data == null || data.Count == 0)
                {
                    Console.WriteLine($"⚠️ File {fileName} không có dữ liệu!");
                    return new List<T>();
                }

                Console.WriteLine($"✅ Đọc thành công {data.Count} record từ {fileName}");

                return data;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Lỗi đọc JSON ({fileName}): {ex.Message}");
                return new List<T>();
            }
        }

        // ================= FIX LỖI CHÍNH =================
        // 👉 DÙNG TRỰC TIẾP TRONG TEST (NHƯ BẠN ĐANG GỌI)
        public static List<T> ReadTestData<T>(string fullPath)
        {
            try
            {
                if (!File.Exists(fullPath))
                {
                    Console.WriteLine($"❌ Không tìm thấy file: {fullPath}");
                    return new List<T>();
                }

                Console.WriteLine($"📂 Đang đọc file: {fullPath}");

                string json = File.ReadAllText(fullPath);

                var data = JsonConvert.DeserializeObject<List<T>>(json);

                if (data == null || data.Count == 0)
                {
                    Console.WriteLine("⚠️ File JSON không có dữ liệu!");
                    return new List<T>();
                }

                Console.WriteLine($"✅ Đọc thành công {data.Count} record");

                return data;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Lỗi đọc JSON: {ex.Message}");
                return new List<T>();
            }
        }


        // ================= LOGIN =================
        public static List<UserData> GetUsers()
        {
            return ReadJson<UserData>("users.json");
        }

        // ================= REGISTER =================
        public static List<RegisterData> GetRegisterData()
        {
            return ReadJson<RegisterData>("registerUsers.json");
        }

        // ================= TRANSFER =================
        /*public static List<TransferFundsData> GetTransferFundsData()
        {
            return ReadJson<TransferFundsData>("transferFunds.json");
        }*/

        // ================= LOGOUT =================
        public static List<LogoutData> GetLogoutData()
        {
            return ReadJson<LogoutData>("logoutUsers.json");
        }

        // ================= FIND TRANSACTION =================
        public static List<FindTransactionData> GetFindTransactionData()
        {
            return ReadJson<FindTransactionData>("findTransactionUsers.json");
        }

        // ================= ACCOUNT OVERVIEW =================
        public static List<AccountOverviewData> GetAccountOverviewData()
        {
            return ReadJson<AccountOverviewData>("accountOverviewUsers.json");
        }

        // ================= OPEN ACCOUNT =================
        public static List<OpenAccountData> GetOpenAccountData()
        {
            return ReadJson<OpenAccountData>("openAccountUsers.json");
        }

        // ================= BILL PAY =================
        public static List<BillPayData> GetBillPayData()
        {
            return ReadJson<BillPayData>("billPayUsers.json");
        }

        // ================= REQUEST LOAN =================
        public static List<RequestLoanData> GetRequestLoanData()
        {
            return ReadJson<RequestLoanData>("requestLoanUsers.json");
        }

        // ================= UPDATE PROFILE =================
        public static List<UpdateProfileData> GetUpdateProfileData()
        {
            return ReadJson<UpdateProfileData>("updateProfileUsers.json");
        }
    }
}