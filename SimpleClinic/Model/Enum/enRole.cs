using System.Text.Json.Serialization;

namespace SimpleClinic.Model.Enum
{
    public class enRole
    {
        [JsonConverter(typeof(JsonStringEnumConverter))]
        public enum enUserRoles
        {
            Admin ,
            Doctor ,
            Receptionist
        };

        public static class RoleNames
        {
            public const string Admin = "Admin";
            public const string Doctor = "Doctor";
            public const string Receptionist = "Receptionist";
        }

    }
}

