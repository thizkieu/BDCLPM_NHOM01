using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SeleniumParaBankTest.TestData
{
    public class UserData
    {
        public string username { get; set; } = "";
        public string password { get; set; } = "";
        public string action { get; set; } = ""; // dùng để phân loại test
        public bool expected { get; set; }
    }
}