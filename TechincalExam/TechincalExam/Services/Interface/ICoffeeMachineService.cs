using TechincalExam.Models;

namespace TechincalExam.Services.Interface
{
    public interface ICoffeeMachineService
    {
        Task<ResponseResultModel> BrewCoffeeAsync();
    }
}
