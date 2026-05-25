using ClinicAppointment.Api.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace ClinicAppointment.Api.Controllers;

// ──────────────────────────────────────────────
//  Root & Health endpoints
// ──────────────────────────────────────────────

[ApiController]
public class RootController : ControllerBase
{
    [HttpGet("/")]
    public IActionResult Root() => Ok(new
    {
        message = "🏥 Clinic Appointment API đang chạy",
        version = "1.0",
        timestamp = DateTime.Now
    });

    [HttpGet("/health")]
    public IActionResult Health() => Ok(new
    {
        status  = "Healthy",
        service = "ClinicAppointment.Api",
        checked_at = DateTime.UtcNow
    });
}

// ──────────────────────────────────────────────
//  Appointment endpoints
// ──────────────────────────────────────────────

[ApiController]
[Route("api/appointments")]
public class AppointmentController : ControllerBase
{
    private readonly IAppointmentService _service;

    public AppointmentController(IAppointmentService service)
    {
        _service = service;
    }

    /// <summary>GET /api/appointments — Lấy tất cả lịch hẹn</summary>
    [HttpGet]
    public IActionResult GetAll()
    {
        var appointments = _service.GetAllAppointments();
        return Ok(new
        {
            total = appointments.Count,
            data  = appointments
        });
    }

    /// <summary>GET /api/appointments/stats — Thống kê tổng quan</summary>
    [HttpGet("stats")]
    public IActionResult GetStats()
    {
        var stats = _service.GetStats();
        return Ok(stats);
    }

    /// <summary>GET /api/appointments/urgent — Bệnh nhân cần ưu tiên</summary>
    [HttpGet("urgent")]
    public IActionResult GetUrgent()
    {
        var urgent = _service.GetUrgentAndPriority();
        return Ok(new
        {
            message = "Danh sách bệnh nhân cần ưu tiên xử lý",
            count   = urgent.Count,
            data    = urgent
        });
    }

    /// <summary>GET /api/appointments/department/{name} — Lọc theo khoa</summary>
    [HttpGet("department/{name}")]
    public IActionResult GetByDepartment(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            return BadRequest(new { error = "Tên khoa không được để trống" });

        var results = _service.GetByDepartment(name);
        return Ok(new
        {
            department = name,
            count      = results.Count,
            data       = results
        });
    }
}

// ──────────────────────────────────────────────
//  Environment / Config endpoint
// ──────────────────────────────────────────────

[ApiController]
public class EnvController : ControllerBase
{
    private readonly IConfiguration _config;
    private readonly IWebHostEnvironment _env;

    public EnvController(IConfiguration config, IWebHostEnvironment env)
    {
        _config = config;
        _env = env;
    }

    [HttpGet("/env")]
    public IActionResult GetEnvironment() => Ok(new
    {
        environment      = _env.EnvironmentName,
        applicationName  = _config["AppSettings:ApplicationName"],
        version          = _config["AppSettings:Version"],
        message          = _config["AppSettings:EnvironmentMessage"],
        dotnet_version   = Environment.Version.ToString(),
        server_time      = DateTime.Now
    });
}