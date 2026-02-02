using Newtonsoft.Json;
using System.Net.Http;
using System.Text.Json;
using TechincalExam.Models;
using TechincalExam.Services.Interface;
using System.Configuration;

namespace TechincalExam.Services
{
    public class WeatherService : IWeatherService
    {
        private readonly string _apiKey;
        private readonly string _defaultCity;
        private readonly HttpClient _httpClient;

        public WeatherService(HttpClient httpClient, string apiKey, string defaultCity)
        {
            _httpClient = httpClient;
            _apiKey = apiKey;
            _defaultCity = defaultCity;
        }

        public async Task<double> GetTemperatureAsync()
        {
            var _city = GetCurrentLocation().Result;

            var url = $"https://api.openweathermap.org/data/2.5/weather?q={_city}&appid={_apiKey}&units=metric";
            var response = await _httpClient.GetAsync(url);

            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                var weatherData = JsonConvert.DeserializeObject<WeatherDataModel>(json);
                if (weatherData == null)
                {
                    throw new Exception("Weather data is null");
                }
                return weatherData.main.temp;
            }
            else
            {
                throw new Exception("Failed to retrieve weather data");
            }
        }

        private async Task<string> GetCurrentLocation()
        {
            // for implementation this section is to get current location
            var result = _defaultCity;

            return await Task.FromResult(result);
        }
    }

}
