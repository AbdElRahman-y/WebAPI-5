using System.ComponentModel.DataAnnotations;

public class PatientDto { public int Id { get; set; } public string Name { get; set; } = ""; public DateTime DateOfBirth { get; set; } }
public class PatientSaveDto : IValidatableObject
{
    [Required, StringLength(100, MinimumLength = 2)] public string Name { get; set; } = "";
    [Required] public DateTime DateOfBirth { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext ctx)
    {
        if (DateOfBirth > DateTime.UtcNow)
            yield return new ValidationResult("DateOfBirth can't be in the future", new[] { nameof(DateOfBirth) });
    }
}

public class DoctorDto { public int Id { get; set; } public string Name { get; set; } = ""; public string Specialization { get; set; } = ""; }
public class DoctorSaveDto
{
    [Required, StringLength(100, MinimumLength = 2)] public string Name { get; set; } = "";
    [Required, StringLength(100)] public string Specialization { get; set; } = "";
}

public class AppointmentDto { public int Id { get; set; } public int PatientId { get; set; } public int DoctorId { get; set; } public DateTime AppointmentDate { get; set; } }
public class AppointmentSaveDto
{
    [Range(1, int.MaxValue)] public int PatientId { get; set; }
    [Range(1, int.MaxValue)] public int DoctorId { get; set; }
    [Required] public DateTime AppointmentDate { get; set; }
}
