namespace SimpleClinic.Dto
{
    public class DtoTotalAppointmentForEechDoctor
    {
        public int DoctorId { get; set; }
        public string DoctorName { get; set; }
        public string Specialization { get; set; }
        public int TotalAppointment { get; set; }
        public int Complate { get; set; }
        public int New  { get; set; }
        public int Canceled  { get; set; }
    }              
}
