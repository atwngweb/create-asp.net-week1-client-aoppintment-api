using ClinicAppointment.Api.Models;

namespace ClinicAppointment.Api.Services;

public interface IAppointmentService
{
    List<Appointment> GetAllAppointments();
    List<Appointment> GetByDepartment(string department);
    List<Appointment> GetUrgentAndPriority();
    AppointmentStats GetStats();
}