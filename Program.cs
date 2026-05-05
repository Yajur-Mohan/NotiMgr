using Yaj.CustomerNotificationsService.Services;

var builder = WebApplication.CreateBuilder(args);

// Controllers are used so this module can be expanded into a full enterprise system later.
builder.Services.AddControllers();

// In-memory storage keeps the ICE task simple. Your database group can replace this with EF Core later.
builder.Services.AddSingleton<INotificationRepository, InMemoryNotificationRepository>();

// Simulated SMS/email sender and real webhook HTTP dispatcher.
builder.Services.AddSingleton<INotificationProvider, ConsoleNotificationProvider>();
builder.Services.AddHttpClient<IWebhookDispatcher, WebhookDispatcher>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("OpenForDemo", policy =>
        policy.AllowAnyHeader()
              .AllowAnyMethod()
              .AllowAnyOrigin());
});

var app = builder.Build();

app.UseCors("OpenForDemo");
app.UseDefaultFiles();
app.UseStaticFiles();

app.MapControllers();

app.MapGet("/", () => Results.Redirect("/index.html"));

app.Run();
