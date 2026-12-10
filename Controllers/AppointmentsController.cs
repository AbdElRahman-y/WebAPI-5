using Microsoft.AspNetCore.Mvc;

[Route("api/[controller]")]
public class AppointmentsController(IUnitOfWork uow) : CrudController<Appointment, AppointmentDto, AppointmentSaveDto>(uow)
{
    private readonly IUnitOfWork _uow = uow;
    protected override AppointmentDto ToDto(Appointment e) => e.ToDto();
    protected override void Apply(AppointmentSaveDto dto, Appointment e) => dto.Apply(e);

    protected override async Task<string?> ValidateAsync(AppointmentSaveDto dto)
    {
        if (!await _uow.AnyAsync<Patient>(dto.PatientId)) return "Patient not found";
        if (!await _uow.AnyAsync<Doctor>(dto.DoctorId)) return "Doctor not found";
        return null;
    }
}
