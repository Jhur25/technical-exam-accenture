namespace TechincalExam.Services.Interface
{
    public interface IWeatherService
    {
        Task<double> GetTemperatureAsync();
    }
}
