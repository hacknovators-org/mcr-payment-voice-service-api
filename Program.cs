using MicrVoicePaymentsService.Services.Payments.Infrastructure.Messaging;
using MicrVoicePaymentsService.Services.Voice.Infrastructure.Speech;

var builder = WebApplication.CreateBuilder(args);

// Add services
builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader();
    });
});
builder.Services.AddServiceBus(builder.Configuration);
builder.Services.AddVoiceModule(builder.Configuration);

var app = builder.Build();

// Configure middleware
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseCors();
app.UseStaticFiles();
app.MapControllers();

// Serve the test HTML file
app.MapGet("/", () => Results.Redirect("/voice-test.html"));
app.MapGet("/voice-test.html", async () => 
{
    var html = await File.ReadAllTextAsync("voice-test.html");
    return Results.Content(html, "text/html");
});

app.Run();
