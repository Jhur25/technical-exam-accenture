using TechincalExam.Services.Interface;

namespace TechincalExam.Services
{
    public class DateTimeProviderService: IDateTimeProvider
    {
            public DateTime Now => DateTime.Now;
    }
}
