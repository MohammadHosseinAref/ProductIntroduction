using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;

namespace ProductIntroduction.Extensions.SDK
{
    public class DateConvert
    {
        public string GermanToPersian(DateTime dt)
        {
            try
            {
                PersianCalendar pcal = new PersianCalendar();
                string month = "", day = "";
                if (Convert.ToInt32(pcal.GetMonth(dt)) > 9)
                {
                    month = Convert.ToInt32(pcal.GetMonth(dt)).ToString();
                }
                else
                {
                    month = "0" + Convert.ToInt32(pcal.GetMonth(dt)).ToString();
                }
                if (Convert.ToInt32(pcal.GetDayOfMonth(dt)) > 9)
                {
                    day = Convert.ToInt32(pcal.GetDayOfMonth(dt)).ToString();
                }
                else
                {
                    day = "0" + Convert.ToInt32(pcal.GetDayOfMonth(dt)).ToString();
                }
                return string.Format("{0}/{1}/{2}", pcal.GetYear(dt), month, day);

            }
            catch
            {
                throw;

            }
        }
        public DateTime PersianToGerman(string date)
        {
            DateTime dt = new DateTime();
            try
            {
                PersianCalendar pcal = new PersianCalendar();
                string[] per = date.Split('/');
                return pcal.ToDateTime(Convert.ToInt32(per[0]),
                    Convert.ToInt32(per[1]), Convert.ToInt32(per[2]), 0, 0, 0, 0);
            }
            catch
            {
                throw;
            }
        }

    }
}
