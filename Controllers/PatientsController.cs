using Microsoft.AspNetCore.Mvc;

[Route("api/[controller]")]
public class PatientsController(IUnitOfWork uow) : CrudController<Patient, PatientDto, PatientSaveDto>(uow)
{
    protected override PatientDto ToDto(Patient e) => e.ToDto();
    protected override void Apply(PatientSaveDto dto, Patient e) => dto.Apply(e);
}
