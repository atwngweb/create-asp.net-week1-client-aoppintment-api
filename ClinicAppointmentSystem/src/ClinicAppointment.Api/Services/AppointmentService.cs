using ClinicAppointment.Api.Data;
using ClinicAppointment.Api.Models;

namespace ClinicAppointment.Api.Services;

public class AppointmentService : IAppointmentService
{
    private readonly List<Appointment> _appointments;

    public AppointmentService()
    {
        _appointments = SampleData.GetAppointments();
    }

    public List<Appointment> GetAllAppointments()
    {
        return _appointments.OrderBy(a => a.AppointmentDate).ToList();
    }

    public List<Appointment> GetByDepartment(string department)
    {
        return _appointments
            .Where(a => a.Department.Contains(department, StringComparison.OrdinalIgnoreCase))
            .OrderBy(a => a.AppointmentDate)
            .ToList();
    }

    public List<Appointment> GetUrgentAndPriority()
    {
        // Logic phân loại: trả về bệnh nhân cần chú ý đặc biệt
        return _appointments
            .Where(a => a.Priority == "Khẩn cấp" || a.Priority == "Ưu tiên")
            .OrderBy(a => a.Priority == "Khẩn cấp" ? 0 : 1)  // Khẩn cấp lên đầu
            .ThenBy(a => a.AppointmentDate)
            .ToList();
    }

    public AppointmentStats GetStats()
    {
        var byDept = _appointments
            .GroupBy(a => a.Department)
            .ToDictionary(g => g.Key, g => g.Count());

        var byDoctor = _appointments
            .GroupBy(a => a.DoctorName)
            .ToDictionary(g => g.Key, g => g.Count());

        var busiestDept = byDept.OrderByDescending(d => d.Value).FirstOrDefault();

        return new AppointmentStats
        {
            TotalAppointments = _appointments.Count,
            Pending    = _appointments.Count(a => a.Status == "Chờ khám"),
            Confirmed  = _appointments.Count(a => a.Status == "Đã xác nhận"),
            Completed  = _appointments.Count(a => a.Status == "Hoàn thành"),
            Cancelled  = _appointments.Count(a => a.Status == "Hủy"),
            UrgentCases   = _appointments.Count(a => a.Priority == "Khẩn cấp"),
            PriorityCases = _appointments.Count(a => a.Priority == "Ưu tiên"),
            NormalCases   = _appointments.Count(a => a.Priority == "Bình thường"),
            ByDepartment  = byDept,
            ByDoctor      = byDoctor,
            BusiestDepartment = busiestDept.Key ?? "N/A"
        };
    }
}