public abstract class BaseEntity
{
    public int Id { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public bool IsDeleted { get; set; }
}

public class Patient : BaseEntity
{
    public string Name { get; set; } = "";
    public DateTime DateOfBirth { get; set; }
    public List<Appointment> Appointments { get; set; } = new();
    public List<Doctor> Doctors { get; set; } = new();
}

public class Doctor : BaseEntity
{
    public string Name { get; set; } = "";
    public string Specialization { get; set; } = "";
    public List<Appointment> Appointments { get; set; } = new();
    public List<Patient> Patients { get; set; } = new();
}

// Join entity for the Patient <-> Doctor many-to-many
public class Appointment : BaseEntity
{
    public int PatientId { get; set; }
    public int DoctorId { get; set; }
    public DateTime AppointmentDate { get; set; }
    public Patient? Patient { get; set; }
    public Doctor? Doctor { get; set; }
}
