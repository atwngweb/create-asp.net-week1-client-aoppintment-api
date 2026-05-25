namespace ClinicAppointment.Api.Models;

public class Appointment
{
    public int Id { get; set; }
    public string PatientName { get; set; } = string.Empty;
    public string PatientPhone { get; set; } = string.Empty;
    public string DoctorName { get; set; } = string.Empty;
    public string Department { get; set; } = string.Empty;
    public DateTime AppointmentDate { get; set; }
    public string Reason { get; set; } = string.Empty;
    public string Priority { get; set; } = "Bình thường";  // Bình thường | Ưu tiên | Khẩn cấp
    public string Status { get; set; } = "Chờ khám";       // Chờ khám | Đã xác nhận | Hoàn thành | Hủy
    public string Notes { get; set; } = string.Empty;
}

public class AppointmentStats
{
    public int TotalAppointments { get; set; }
    public int Pending { get; set; }          // Chờ khám
    public int Confirmed { get; set; }        // Đã xác nhận
    public int Completed { get; set; }        // Hoàn thành
    public int Cancelled { get; set; }        // Hủy
    public int UrgentCases { get; set; }      // Khẩn cấp
    public int PriorityCases { get; set; }    // Ưu tiên
    public int NormalCases { get; set; }      // Bình thường
    public Dictionary<string, int> ByDepartment { get; set; } = new();
    public Dictionary<string, int> ByDoctor { get; set; } = new();
    public string BusiestDepartment { get; set; } = string.Empty;
}