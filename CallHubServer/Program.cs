using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.AspNetCore.SignalR;

var builder = WebApplication.CreateBuilder(args);

// Allow all origins (for testing)
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyHeader().AllowAnyMethod().AllowAnyOrigin();
    });
});

// Register SignalR
builder.Services.AddSignalR();

// Allow Android to connect
builder.WebHost.UseUrls("http://0.0.0.0:7295");

var app = builder.Build();

app.UseCors();

app.MapHub<CallHub>("/callhub");

app.Run();
