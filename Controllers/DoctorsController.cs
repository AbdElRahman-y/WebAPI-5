using Microsoft.AspNetCore.Mvc;

[Route("api/[controller]")]
public class DoctorsController(IUnitOfWork uow) : CrudController<Doctor, DoctorDto, DoctorSaveDto>(uow)
{
    protected override DoctorDto ToDto(Doctor e) => e.ToDto();
    protected override void Apply(DoctorSaveDto dto, Doctor e) => dto.Apply(e);
}
