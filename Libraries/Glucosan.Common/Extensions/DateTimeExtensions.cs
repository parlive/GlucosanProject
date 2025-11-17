using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PersianDate;

namespace Glucosan.Common.Extensions
{
    public static class DateTimeExtensions
    {
        public static string ToPersianInterval(DateTime? _created)
        {
            if (_created != null)
            {
                DateTime created = (DateTime)_created;
                var interval = DateTime.Now - created;

                if (interval.TotalDays < 1)
                {
                    if (interval.TotalHours < 1)
                    {
                        if (interval.TotalMinutes < 1)
                        {
                            return "لحظاتی پیش";
                        }
                        else
                        {
                            var minutes = ((int)interval.TotalMinutes).ToString().ToPersianDigits();
                            return $"{minutes} دقیقه پیش";
                        }
                    }
                    else
                    {
                        var hours = ((int)interval.TotalHours).ToString().ToPersianDigits();
                        return $"{hours} ساعت پیش";
                    }
                }
                else if (interval.TotalDays < 30)
                {
                    var days = ((int)interval.TotalDays).ToString().ToPersianDigits();
                    return $"{days} روز پیش";
                }
                else if (interval.TotalDays < 365)
                {
                    var months = ((int)(interval.TotalDays / 30)).ToString().ToPersianDigits();
                    return $"{months} ماه پیش";
                }
                else
                {
                    var years = ((int)(interval.TotalDays / 365)).ToString().ToPersianDigits();
                    return $"{years} سال پیش";
                }
            }
            else
                return "";
        }

        public static string ToPersianDateTime(DateTime? _date)
        {
           string result= PersianDate.Standard.ConvertDate.ToFa(_date,"F");
            return result;
        }
        public static string ToPersianDate(DateTime? _date)
        {
           string result= PersianDate.Standard.ConvertDate.ToFa(_date, "yyyy/MM/dd ");
            return result;
        }
         public static string ToStringEnDate(DateTime _date)
        {

            string result =  _date.Month + "/" + _date.Day +"/" + _date.Year;
            return result;
        }

        public static string ToPersianYear(DateTime? _date)
        {
            string result = PersianDate.Standard.ConvertDate.ToFa(_date, "yyyy");
            return result;
        }

        public static string ToPersianMonth(DateTime? _date)
        {
            string result = PersianDate.Standard.ConvertDate.ToFa(_date, "MMM");
            return result;
        }
    }
}
