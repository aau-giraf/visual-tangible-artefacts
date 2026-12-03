using Backendv2.DB.Data.Models.DummyCoreModels;
using Backendv2.DB.Data.Models.VTAModels;
using Backendv2.src.API.Controllers;
using Backendv2.src.API.Routes;
using Backendv2.src.API.Routes.artefacts;
using DotNetEnv;
using Microsoft.EntityFrameworkCore;
using Backendv2.src.API.Extensions;

//Used to get the information from the .env file 
Env.TraversePath().Load();


var builder = WebApplication.CreateBuilder(args);


// ---------------------------------------------------------------------------
// Service registration
// All services are registered here. Connection strings and external URLs are
// read from configuration (.env), so nothing environment-specific is hardcoded.
// ---------------------------------------------------------------------------

//Adds the VTA databse context to the application 
builder.Services.AddDbContext<VtaContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("VTAConnectionString"))
           .LogTo(Console.WriteLine, LogLevel.Information)
           ); // prints SQL to console

// Adds the HttpClient service to the application, which allows for making HTTP requests to the external Core API.
// note: The base address for the Core API is set to "http://localhost:8080/", 
// which should be updated to the actual address of the Core API in a production environment.
// This can be chnaged in the .env file by changing the value of the CORE_API_URL variable.
builder.Services.AddHttpClient("CoreAPI", client =>
{
    client.BaseAddress = new Uri(builder.Configuration["CORE_API_URL"]
        ?? throw new InvalidOperationException("CORE_API_URL is not set"));
});

// Adds JWT authentication to the application, using the configuration settings from the .env file.
builder.Services.AddJwtAuth(builder.Configuration);


//Adds the DummyCore databse context to the application
builder.Services.AddDbContext<DummyCoreContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DummyCoreConnectionString"))
        .LogTo(Console.WriteLine, LogLevel.Information)); // prints SQL to console

//Adds the TTS handler and its HttpClient to the application, pointed at the AI API
builder.Services.AddHttpClient<TtsHandler>(c =>
    c.BaseAddress = new Uri(builder.Configuration["AI_API_URL"]
    ?? throw new InvalidOperationException("AI_API_URL is not set"))); // Throws on first use if AI_API_URL is not defined in .env

// ---------------------------------------------------------------------------


var app = builder.Build();

app.UseForwardedHeaders();
app.UseHttpsRedirection();


// ---------------------------------------------------------------------------
// Authentication and Authorization
// The following lines are commented out for now, but should be uncommented when JWT authentication is implemented.
// ---------------------------------------------------------------------------
// app.UseAuthentication();
// app.UseAuthorization();
// ---------------------------------------------------------------------------

// Temporary DB smoke tests (only in Development)
if (app.Environment.IsDevelopment())
{
    app.UseTempDebug();

    app.MapGroup("/dbtest")
        .MapDbTestRoutes();
}

// Add .RequireAuthorization() when JWT authentication is implemented
// fx:
/* 
 * app.MapGroup("/users/{id}/boards")
 *  .RequireAuthorization()
 *  .MapBoardsRoutes();
*/


app.MapGroup("/users")
    .MapUsersRoutes();

app.MapGroup("/users/{id}/boards")
    .MapBoardsRoutes();

app.MapGroup("/users/{id}/boards/{boardid}/images")
    .MapArtefactRoutes();

app.MapGroup("/ai")
    .MapTtsRoutes();

app.Run();


