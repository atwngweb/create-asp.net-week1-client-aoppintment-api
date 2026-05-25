using ClinicAppointment.Api.Models;

namespace ClinicAppointment.Api.Data;

public static class SampleData
{
    public static List<Appointment> GetAppointments() => new()
    {
        new Appointment
        {
            Id = 1,
            PatientName = "Nguyễn Văn An",
            PatientPhone = "0901234567",
            DoctorName = "BS. Trần Minh Khoa",
            Department = "Tim mạch",
            AppointmentDate = new DateTime(2025, 6, 10, 9, 0, 0),
            Reason = "Kiểm tra huyết áp định kỳ",
            Priority = "Bình thường",
            Status = "Đã xác nhận",
            Notes = "Bệnh nhân có tiền sử tăng huyết áp"
        },
        new Appointment
        {
            Id = 2,
            PatientName = "Lê Thị Bích",
            PatientPhone = "0912345678",
            DoctorName = "BS. Phạm Thị Hoa",
            Department = "Nội tổng quát",
            AppointmentDate = new DateTime(2025, 6, 10, 10, 30, 0),
            Reason = "Sốt cao liên tục 3 ngày",
            Priority = "Ưu tiên",
            Status = "Chờ khám",
            Notes = "Nhiệt độ 39.5°C, cần khám gấp"
        },
        new Appointment
        {
            Id = 3,
            PatientName = "Trần Quốc Bảo",
            PatientPhone = "0923456789",
            DoctorName = "BS. Nguyễn Đức Long",
            Department = "Chỉnh hình",
            AppointmentDate = new DateTime(2025, 6, 11, 8, 0, 0),
            Reason = "Đau lưng mãn tính",
            Priority = "Bình thường",
            Status = "Đã xác nhận",
            Notes = "Làm việc văn phòng 8 tiếng/ngày"
        },
        new Appointment
        {
            Id = 4,
            PatientName = "Phạm Thị Cẩm",
            PatientPhone = "0934567890",
            DoctorName = "BS. Lê Văn Tâm",
            Department = "Da liễu",
            AppointmentDate = new DateTime(2025, 6, 11, 14, 0, 0),
            Reason = "Dị ứng da, nổi mẩn đỏ",
            Priority = "Bình thường",
            Status = "Chờ khám",
            Notes = "Dị ứng xuất hiện sau khi dùng mỹ phẩm mới"
        },
        new Appointment
        {
            Id = 5,
            PatientName = "Hoàng Minh Dũng",
            PatientPhone = "0945678901",
            DoctorName = "BS. Trần Minh Khoa",
            Department = "Tim mạch",
            AppointmentDate = new DateTime(2025, 6, 12, 9, 30, 0),
            Reason = "Đau ngực, khó thở",
            Priority = "Khẩn cấp",
            Status = "Đã xác nhận",
            Notes = "Cần theo dõi điện tim"
        },
        new Appointment
        {
            Id = 6,
            PatientName = "Vũ Thị Diệu",
            PatientPhone = "0956789012",
            DoctorName = "BS. Nguyễn Thị Mai",
            Department = "Sản phụ khoa",
            AppointmentDate = new DateTime(2025, 6, 12, 11, 0, 0),
            Reason = "Khám thai định kỳ tuần 20",
            Priority = "Bình thường",
            Status = "Đã xác nhận",
            Notes = "Lần khám thứ 4 trong thai kỳ"
        },
        new Appointment
        {
            Id = 7,
            PatientName = "Đặng Văn Ems",
            PatientPhone = "0967890123",
            DoctorName = "BS. Phạm Thị Hoa",
            Department = "Nội tổng quát",
            AppointmentDate = new DateTime(2025, 6, 13, 8, 30, 0),
            Reason = "Tiểu đường kiểm tra định kỳ",
            Priority = "Ưu tiên",
            Status = "Hoàn thành",
            Notes = "HbA1c cần theo dõi"
        },
        new Appointment
        {
            Id = 8,
            PatientName = "Bùi Thị Flan",
            PatientPhone = "0978901234",
            DoctorName = "BS. Lê Văn Tâm",
            Department = "Da liễu",
            AppointmentDate = new DateTime(2025, 6, 13, 15, 0, 0),
            Reason = "Tái khám sau điều trị viêm da",
            Priority = "Bình thường",
            Status = "Hoàn thành",
            Notes = "Đã điều trị 2 tuần, cần đánh giá tiến triển"
        },
        new Appointment
        {
            Id = 9,
            PatientName = "Ngô Thành Giám",
            PatientPhone = "0989012345",
            DoctorName = "BS. Nguyễn Đức Long",
            Department = "Chỉnh hình",
            AppointmentDate = new DateTime(2025, 6, 14, 10, 0, 0),
            Reason = "Đau khớp gối sau tai nạn",
            Priority = "Khẩn cấp",
            Status = "Chờ khám",
            Notes = "Tai nạn xe máy 2 ngày trước"
        },
        new Appointment
        {
            Id = 10,
            PatientName = "Lý Thị Hằng",
            PatientPhone = "0990123456",
            DoctorName = "BS. Nguyễn Thị Mai",
            Department = "Sản phụ khoa",
            AppointmentDate = new DateTime(2025, 6, 15, 9, 0, 0),
            Reason = "Siêu âm kiểm tra",
            Priority = "Bình thường",
            Status = "Đã xác nhận",
            Notes = "Chuẩn bị đặt lịch sinh"
        }
    };
}