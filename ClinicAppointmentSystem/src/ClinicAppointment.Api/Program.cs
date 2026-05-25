using ClinicAppointment.Api.Middleware;
using ClinicAppointment.Api.Services;

var builder = WebApplication.CreateBuilder(args);

// ── Dependency Injection ──────────────────────
builder.Services.AddScoped<IAppointmentService, AppointmentService>();

// ── Controllers & Swagger ─────────────────────
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new()
    {
        Title       = "Clinic Appointment API",
        Version     = "v1",
        Description = "API quản lý lịch hẹn khám bệnh"
    });
});

var app = builder.Build();

// ── Middleware Pipeline ───────────────────────
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Clinic Appointment API v1");
        c.RoutePrefix = "swagger";
    });
}

app.UseHttpsRedirection();
app.UseRequestLogging();   // Custom logging middleware
app.MapControllers();

app.Run();