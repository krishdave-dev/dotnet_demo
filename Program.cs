using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

var builder = WebApplication.CreateBuilder(args);


builder.WebHost.ConfigureKestrel(options =>
{
    //kestrel checks internet traffic 
    options.ListenLocalhost(5075);
});

//swager setup
builder.Services.AddControllers();//dependency injection import
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();//dependency injection import

var app = builder.Build();

if (app.Environment.IsDevelopment())//hosting import
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "My User API v1");
        options.RoutePrefix = "swagger";
    });
}

app.MapControllers();

Console.WriteLine("Starting Web API with Swagger...");
Console.WriteLine("Interact with your API at: http://localhost:5100/swagger");
//Console.ReadKey();
app.Run();