using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Glucosan.Common.Extensions
{
    public static class StringExtensions
    {
        public static string ToPersianDigits(this string str)
        {
            return str.Replace("0", "۰")
                      .Replace("1", "۱")
                      .Replace("2", "۲")
                      .Replace("3", "۳")
                      .Replace("4", "۴")
                      .Replace("5", "۵")
                      .Replace("6", "۶")
                      .Replace("7", "۷")
                      .Replace("8", "۸")
                      .Replace("9", "۹");
        }
    }
}
