namespace SimpleClinic.Dto
{
    public class DashboardStatsDto
    {
        public int TotalPatients { get; set; }
        public int TotalDoctors { get; set; }
        public int TotalAppointments { get; set; }
        public decimal TotalIncome { get; set; }

        public int AppointmentsToday { get; set; }
        public int AppointmentsThisMonth { get; set; }
        public decimal IncomeToday { get; set; }
        public decimal IncomeThisMonth { get; set; }

        public List<DoctorPerformanceDto> TopDoctors { get; set; }
        public List<PaymentMethodStatsDto> PaymentMethodStats { get; set; }
    }


    public class DoctorPerformanceDto
    {
        public string DoctorName { get; set; }
        public int AppointmentCount { get; set; }
        public decimal TotalIncome { get; set; }
    }

    public class PaymentMethodStatsDto
    {
        public string PaymentMethod { get; set; }
        public decimal TotalAmount { get; set; }
    }
}
