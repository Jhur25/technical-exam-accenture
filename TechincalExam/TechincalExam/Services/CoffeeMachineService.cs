using TechincalExam.Models;
using TechincalExam.Services.Interface;
using TechincalExam.Utility;

namespace TechincalExam.Services
{
    public class CoffeeMachineService : ICoffeeMachineService
    {
        private int _callCount = 0;
        private readonly IWeatherService _weatherService;
        private readonly IDateTimeProvider _dateTimeProvider;

        public CoffeeMachineService(IWeatherService weatherService, IDateTimeProvider dateTimeProvider)
        {
            _weatherService = weatherService;
            _dateTimeProvider = dateTimeProvider;
        }

        public async Task<ResponseResultModel> BrewCoffeeAsync()
        {
            if (_dateTimeProvider.Now.Date == new DateTime(_dateTimeProvider.Now.Year, 4, 1))
            {
                throw new CoffeeMachineException(418);
            }

            _callCount++;
            if (_callCount % 5 == 0)
            {
                throw new CoffeeMachineException(503);
            }

            var temperature = await _weatherService.GetTemperatureAsync();
            var message = temperature > 30 ? "Your refreshing iced coffee is ready" : "Your piping hot coffee is ready";

            var result = new ResponseResultModel
            {
                message = message,
                prepared = DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ssK")
            };

            return result;
        }
    }

}