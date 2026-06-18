using AutoMapper;
using System.Globalization;

namespace SportClubProject.Application.Converter
{
    public class GregorianToPersianConverter : IValueConverter<DateTime, string>
    {
        public string Convert(DateTime sourceMember, ResolutionContext context)
        {
            PersianCalendar pc = new PersianCalendar();
            return $"{pc.GetYear(sourceMember)}/{pc.GetMonth(sourceMember)}/{pc.GetDayOfMonth(sourceMember)}";
        }
    }
}
