using Shared;
using Shared.Errors;
using Shared.Health;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSharedErrorHandling();

//Add Modules to Main Program
var modules = new IModule[]
{
    new HealthChecksExtensions(),
    // new TestModule();
};

foreach (var module in modules)
{
    module.AddModule(builder.Services, builder.Configuration);
}


var app = builder.Build();

app.UseExceptionHandler();
// app.UseAuthentication();
// app.UseAuthorization();


app.MapGet("/", () => "Hello World!");
app.MapGet("/healthz", () => "Healthy");

foreach (var module in modules)
{
    module.MapEndpoints(app);
}

app.Run();
