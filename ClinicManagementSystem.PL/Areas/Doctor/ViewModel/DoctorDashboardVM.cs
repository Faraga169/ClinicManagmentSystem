namespace ClinicManagementSystem.PL.Areas.Doctor.ViewModel
{
    public class DoctorDashboardVM
    {
        public int PendingAppointments { get; set; }
        public int ApprovedAppointments { get; set; }
        public int CompletedAppointments { get; set; }
        public int TotalPatients { get; set; }
    }
}
