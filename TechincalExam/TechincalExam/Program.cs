using TechincalExam.Services;
using TechincalExam.Services.Interface;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddHttpClient<IWeatherService, WeatherService>((client, provider) =>
{
    var apiKey = builder.Configuration["WeatherApiKey"];
    var defaultCity = builder.Configuration["DefaultCity"];
    return new WeatherService(client, apiKey, defaultCity);
});
builder.Services.AddControllers();
builder.Services.AddScoped<IDateTimeProvider, DateTimeProviderService>();
builder.Services.AddScoped<ICoffeeMachineService, CoffeeMachineService>();

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
