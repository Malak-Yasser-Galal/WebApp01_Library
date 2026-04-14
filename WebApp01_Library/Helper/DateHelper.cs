namespace WebApp01_Library.Helper
{
    public class DateHelper
    {
        public static string FormatDate(DateTime date)
        {
            return date.ToString("yyyy-MM-dd");
        }

        public static bool IsOverdue(DateTime returnDate)
        {
            return DateTime.Now > returnDate;
        }
    }
}
