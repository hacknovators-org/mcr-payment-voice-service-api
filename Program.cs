using MicrVoicePaymentsService.Services.Payments.Infrastructure.Messaging;
using MicrVoicePaymentsService.Services.Voice.Infrastructure.Speech;
using MicrVoicePaymentsService.Services.Payments.Infrastructure.Auth;

var builder = WebApplication.CreateBuilder(args);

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
builder.Services.AddAuthServices(builder.Configuration);

var app = builder.Build();

// Configure middleware
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseCors();
app.UseStaticFiles();
app.UseRouting();
app.UseMiddleware<AuthMiddleware>();
app.MapControllers();

// Serve the test HTML file
app.MapGet("/", () => Results.Redirect("/voice-test.html"));
app.MapGet("/voice-test.html", async () => 
{
    var html = await File.ReadAllTextAsync("voice-test.html");
    return Results.Content(html, "text/html");
});

app.Run();
