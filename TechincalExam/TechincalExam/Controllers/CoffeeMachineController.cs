using Microsoft.AspNetCore.Mvc;
using System;
using TechincalExam.Services.Interface;
using TechincalExam.Utility;

[ApiController]
[Route("[controller]")]
public class CoffeeMachineController : ControllerBase
{
    private readonly ICoffeeMachineService _coffeeMachineService;

    public CoffeeMachineController(ICoffeeMachineService coffeeMachineService)
    {
        _coffeeMachineService = coffeeMachineService;
    }

    [HttpGet("brew-coffee")]
    public async Task<IActionResult> BrewCoffee()
    {
        try
        {
            var response = await _coffeeMachineService.BrewCoffeeAsync();
            return Ok(response);
        }
        catch (CoffeeMachineException ex)
        {
            return StatusCode(ex.StatusCode);
        }
    }
}