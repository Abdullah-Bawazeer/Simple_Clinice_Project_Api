namespace SimpleClinic.Model.Enum
{
    public class clsEnum
    {

        public enum enAppointmentStatus : byte
        {
            New = 0,
            InProgress = 1,
            Canceled = 2,
            Completed = 4
        }


        public static string GetStatusDisplayName(enAppointmentStatus status)
        {
            return status switch
            {
                enAppointmentStatus.New => "New",
                enAppointmentStatus.InProgress => " InProgress",
                enAppointmentStatus.Canceled => "Canceled",
                enAppointmentStatus.Completed => "Completed",
                _ => "UnKnown "
            };
        }

        public static enAppointmentStatus  GetStatusByName(string status)
        {
            return status switch
            {
                "New" => enAppointmentStatus.New,
                " InProgress" => enAppointmentStatus.InProgress,
                "Canceled" => enAppointmentStatus.Canceled,
                "Completed" => enAppointmentStatus.Completed,
               _=> throw new ArgumentException("Invalid status value")
            }; 
        }
    }
}
