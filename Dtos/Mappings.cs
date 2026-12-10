public static class Mappings
{
    public static PatientDto ToDto(this Patient e) => new() { Id = e.Id, Name = e.Name, DateOfBirth = e.DateOfBirth };
    public static void Apply(this PatientSaveDto d, Patient e) { e.Name = d.Name; e.DateOfBirth = d.DateOfBirth; }

    public static DoctorDto ToDto(this Doctor e) => new() { Id = e.Id, Name = e.Name, Specialization = e.Specialization };
    public static void Apply(this DoctorSaveDto d, Doctor e) { e.Name = d.Name; e.Specialization = d.Specialization; }

    public static AppointmentDto ToDto(this Appointment e) =>
        new() { Id = e.Id, PatientId = e.PatientId, DoctorId = e.DoctorId, AppointmentDate = e.AppointmentDate };
    public static void Apply(this AppointmentSaveDto d, Appointment e)
    { e.PatientId = d.PatientId; e.DoctorId = d.DoctorId; e.AppointmentDate = d.AppointmentDate; }
}
