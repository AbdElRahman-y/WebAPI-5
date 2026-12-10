using Microsoft.AspNetCore.Mvc;

[ApiController]
public abstract class CrudController<TEntity, TDto, TSave>(IUnitOfWork uow) : ControllerBase
    where TEntity : BaseEntity, new()
{
    protected abstract TDto ToDto(TEntity e);
    protected abstract void Apply(TSave dto, TEntity e);
    // return an error message to reject the request, or null if OK
    protected virtual Task<string?> ValidateAsync(TSave dto) => Task.FromResult<string?>(null);

    protected ILogger Logger => HttpContext.RequestServices.GetRequiredService<ILoggerFactory>().CreateLogger(GetType());

    private IActionResult NotFoundResponse() => NotFound(ApiResponse<object>.Fail("Not found"));

    [HttpGet]
    public async Task<IActionResult> GetAll(int page = 1, int pageSize = 10)
    {
        page = Math.Max(page, 1);
        pageSize = Math.Clamp(pageSize, 1, 50);
        var (items, total) = await uow.Repo<TEntity>().GetPagedAsync(page, pageSize);
        var result = new PagedResult<TDto>
        {
            Items = items.Select(ToDto).ToList(), Page = page, PageSize = pageSize, TotalCount = total
        };
        return Ok(ApiResponse<PagedResult<TDto>>.Ok(result));
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var e = await uow.Repo<TEntity>().GetByIdAsync(id);
        if (e is null) return NotFoundResponse();
        return Ok(ApiResponse<TDto>.Ok(ToDto(e)));
    }

    [HttpPost]
    public async Task<IActionResult> Create(TSave dto)
    {
        var error = await ValidateAsync(dto);
        if (error is not null) return BadRequest(ApiResponse<object>.Fail(error));
        var e = new TEntity();
        Apply(dto, e);
        await uow.Repo<TEntity>().AddAsync(e);
        await uow.SaveAsync();
        Logger.LogInformation("Created {Type} #{Id}", typeof(TEntity).Name, e.Id);
        return CreatedAtAction(nameof(GetById), new { id = e.Id }, ApiResponse<TDto>.Ok(ToDto(e), "Created"));
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, TSave dto)
    {
        var e = await uow.Repo<TEntity>().GetByIdAsync(id);
        if (e is null) return NotFoundResponse();
        var error = await ValidateAsync(dto);
        if (error is not null) return BadRequest(ApiResponse<object>.Fail(error));
        Apply(dto, e);
        await uow.SaveAsync();
        Logger.LogInformation("Updated {Type} #{Id}", typeof(TEntity).Name, id);
        return Ok(ApiResponse<TDto>.Ok(ToDto(e), "Updated"));
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var e = await uow.Repo<TEntity>().GetByIdAsync(id);
        if (e is null) return NotFoundResponse();
        uow.Repo<TEntity>().Delete(e);
        await uow.SaveAsync();
        Logger.LogInformation("Soft-deleted {Type} #{Id}", typeof(TEntity).Name, id);
        return Ok(ApiResponse<object>.Ok(new { }, "Deleted"));
    }
}
