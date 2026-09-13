using Microsoft.Office.Interop.Excel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.XPath;

namespace Excel_Toy_Collection.Summary
{
    internal class Yet_Another_Summary
    {
        public List<object> values = new List<object>();
        public List<double> nums = new List<double>();
        public List<string> strings = new List<string>();
        public List<decimal> currencys = new List<decimal>();
        public List<DateTime> dates = new List<DateTime>();
        public Range pickedRange;
        public Yet_Another_Summary(Range rng)
        {
            pickedRange = rng;
            foreach (Range cell in rng)
            {
                object value = cell.Value;
                values.Add(value);
                if (value.GetType() == typeof(double))
                {
                    nums.Add((double)value);
                }
                if (value.GetType() == typeof(string))
                {
                    strings.Add((string)value);
                }
                if (value.GetType() == typeof(decimal))
                {
                    currencys.Add((decimal)value);
                }
                if (value.GetType() == typeof(DateTime))
                {
                    dates.Add((DateTime)value);
                }
            }
        }

        public double HarmonicMean()
        {
            if (!nums.Any()) return double.NaN;
            double HM = 0;
            foreach (double val in nums)
            {
                HM += (1 / val);
            }
            HM = nums.Count / HM;
            return HM;
        }
        public double GeometricMean()
        {
            if (!nums.Any()) return double.NaN;
            double GM = 1;
            foreach (double val in nums)
            {
                GM *= val;
            }
            GM = Math.Pow(GM, (1.0 / nums.Count));
            return GM;
        }
        public double ArithmeticMean()
        {
            if (!nums.Any()) return double.NaN;
            double AM = 0;
            foreach (double val in nums)
            {
                AM += val;
            }
            AM = AM / nums.Count;
            return AM;
        }
        public double QuadraticMean()
        {
            if (!nums.Any()) return double.NaN;
            double QM = 0;
            foreach (double val in nums)
            {
                QM += Math.Pow(val,2);
            }
            QM = QM / nums.Count;
            QM = Math.Pow(QM, (1.0 / 2));
            return QM;
        }
        public double CubicMean()
        {
            if (!nums.Any()) return double.NaN;
            double CM = 0;
            foreach (double val in nums)
            {
                CM += Math.Pow(val, 3);
            }
            CM = CM / nums.Count;
            CM = Math.Pow(CM, (1.0 / 3));
            return CM;
        }

        public double Min()
        {
            if (!nums.Any()) return double.NaN;
            double result = double.PositiveInfinity;
            foreach (double val in nums)
            {
                result = (result < val ? result : val);
            }
            return result;
        }
        public double Max()
        {
            if (!nums.Any()) return double.NaN;
            double result = double.NegativeInfinity;
            foreach (double val in nums)
            {
                result = (result > val ? result : val);
            }
            return result;
        }
        public double Median()
        {
            if (!nums.Any()) return double.NaN;
            double result;
            List<double> sorted = nums.OrderBy(i=>i).ToList();
            int mid = sorted.Count / 2;
            if (mid % 2 != 0)
            {
                result = sorted[mid];
            }
            else
            {
                result = (sorted[mid - 1] + sorted[mid]) / 2;
            }
            return result;
        }
        public double Mode()
        {
            if (!nums.Any()) return double.NaN;
            double result;
            result = nums.GroupBy(i => i).OrderByDescending(grp => grp.Count()).Select(grp => grp.Key).First();
            return result;
        }

        public string LongestString()
        {
            if (!strings.Any()) return string.Empty;
            string result = strings.OrderByDescending(i=>i.Length).First();
            return result;
        }
        public string ShortestString()
        {
            if (!strings.Any()) return string.Empty;
            string result = strings.OrderBy(i => i.Length).First();
            return result;
        }
        public string MostCommonString()
        {
            if (!strings.Any()) return string.Empty;
            string result = strings.GroupBy(i => i).OrderByDescending(grp => grp.Count()).Select(grp => grp.Key).First();
            return result;
        }

        public int MondayDates()
        {
            if (!dates.Any()) return 0;
            int result = dates.GroupBy(i => i.DayOfWeek).Where(grp => grp.Key == DayOfWeek.Monday).Select(grp => grp.Count()).First();
            return result;
        }
        public int TuesdayDates()
        {
            if (!dates.Any()) return 0;
            int result = dates.GroupBy(i => i.DayOfWeek).Where(grp => grp.Key == DayOfWeek.Tuesday).Select(grp => grp.Count()).First();
            return result;
        }
        public int WednesdayDates()
        {
            if (!dates.Any()) return 0;
            int result = dates.GroupBy(i => i.DayOfWeek).Where(grp => grp.Key == DayOfWeek.Wednesday).Select(grp => grp.Count()).First();
            return result;
        }
        public int ThursdayDates()
        {
            if (!dates.Any()) return 0;
            int result = dates.GroupBy(i => i.DayOfWeek).Where(grp => grp.Key == DayOfWeek.Thursday).Select(grp => grp.Count()).First();
            return result;
        }
        public int FridayDates()
        {
            if (!dates.Any()) return 0;
            int result = dates.GroupBy(i => i.DayOfWeek).Where(grp => grp.Key == DayOfWeek.Friday).Select(grp => grp.Count()).First();
            return result;
        }
        public int SaturdayDates()
        {
            if (!dates.Any()) return 0;
            int result = dates.GroupBy(i => i.DayOfWeek).Where(grp => grp.Key == DayOfWeek.Saturday).Select(grp => grp.Count()).First();
            return result;
        }
        public int SundayDates()
        {
            if (!dates.Any()) return 0;
            int result = dates.GroupBy(i => i.DayOfWeek).Where(grp => grp.Key == DayOfWeek.Sunday).Select(grp => grp.Count()).First();
            return result;
        }
    }
}
