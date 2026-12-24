using System.Text.Json.Serialization;

namespace ClinicManagementSystem.Entities.Enums;

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum AppointmentStatus
{
    Scheduled = 1,
    Completed,
    Cancelled
}
