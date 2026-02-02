
using Microsoft.AspNetCore.Http;
using Moq;
using TechincalExam.Models;
using TechincalExam.Services;
using TechincalExam.Services.Interface;
using TechincalExam.Utility;

namespace CoffeeMachineServiceTest
{
    public class CoffeeMachineServiceTests
    {
        [Fact]
        public async Task BrewCoffee_ReturnsOk_WhenNormalConditions()
        {
            // Arrange
            var weatherServiceMock = new Mock<IWeatherService>();
            weatherServiceMock.Setup(x => x.GetTemperatureAsync());
            var dateTimeProviderMock = new Mock<IDateTimeProvider>();
            dateTimeProviderMock.Setup(x => x.Now).Returns(DateTime.Now); ;
            var service = new CoffeeMachineService(weatherServiceMock.Object, dateTimeProviderMock.Object);

            // Act
            var result = await service.BrewCoffeeAsync();

            // Assert
            Assert.IsType<ResponseResultModel>(result);

        }

        [Fact]
        public async Task BrewCoffee_Returns503_WhenOutOfCoffee()
        {
            // Arrange
            var weatherServiceMock = new Mock<IWeatherService>();
            weatherServiceMock.Setup(x => x.GetTemperatureAsync());
            var dateTimeProviderMock = new Mock<IDateTimeProvider>();
            dateTimeProviderMock.Setup(x => x.Now).Returns(DateTime.Now); ;
            var service = new CoffeeMachineService(weatherServiceMock.Object, dateTimeProviderMock.Object);

            // Act & Assert
            for (int i = 0; i < 4; i++)
            {
                _ = service.BrewCoffeeAsync();
            }
            await Assert.ThrowsAsync<CoffeeMachineException>(() => service.BrewCoffeeAsync());
        }

        [Fact]
        public async Task BrewCoffee_Returns418_WhenAprilFoolsDay()
        {
            // Arrange
            var weatherServiceMock = new Mock<IWeatherService>();
            var dateTimeProviderMock = new Mock<IDateTimeProvider>();
            dateTimeProviderMock.Setup(x => x.Now).Returns(new DateTime(2025, 4, 1));
            var service = new CoffeeMachineService(weatherServiceMock.Object, dateTimeProviderMock.Object);

            // Act & Assert
            await Assert.ThrowsAsync<CoffeeMachineException>(() =>  service.BrewCoffeeAsync());
        }

        [Fact]
        public async Task BrewCoffee_ReturnsOk_WhenHotConditions()
        {
            var temperature = 35; 

            // Arrange
            var weatherServiceMock = new Mock<IWeatherService>();
            weatherServiceMock.Setup(x => x.GetTemperatureAsync()).ReturnsAsync(temperature);
            var dateTimeProviderMock = new Mock<IDateTimeProvider>();
            dateTimeProviderMock.Setup(x => x.Now).Returns(DateTime.Now);
            var service = new CoffeeMachineService(weatherServiceMock.Object, dateTimeProviderMock.Object);

            // Act
            var result = await service.BrewCoffeeAsync();

            // Assert
            Assert.Equal("Your refreshing iced coffee is ready", result.message);
        }

    }
}