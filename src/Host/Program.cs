using Shared;
using Shared.Health;

var builder = WebApplication.CreateBuilder(args);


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

app.MapGet("/", () => "Hello World!");
app.MapGet("/healthz", () => "Healthy");

foreach (var module in modules)
{
    module.MapEndpoints(app);
}

app.Run();
