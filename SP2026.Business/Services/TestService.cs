using Mapster;
using SP2026.Business.Models;
using SP2026.Business.Services.Interfaces;
using SP2026.Infrastructure.Entities;
using SP2026.Infrastructure.Repositories.Interfaces;

namespace SP2026.Business.Services;

public class TestService : ITestService
{
    private readonly IRepository<TestModel> _repository;

    public TestService(IRepository<TestModel> repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<TestModelDto>> GetAll()
    {
        var models = await _repository.GetAllAsync();

        return models.Adapt<IEnumerable<TestModelDto>>();
    }

    public async Task<TestModelDto> GetById(Guid id)
    {
        var model = await _repository.GetByIdAsync(id);

        if (model == null) throw new KeyNotFoundException("Entity not found");

        return model.Adapt<TestModelDto>();
    }

    public async Task Create(TestModelDto model)
    {
        var entity = model.Adapt<TestModel>();
        _repository.Add(entity);
        await _repository.SaveChangesAsync();
    }

    public async Task Update(Guid id, TestModelDto model)
    {
        var entity = await _repository.GetByIdAsync(id);
        if (entity == null) throw new KeyNotFoundException("Entity not found");

        entity = model.Adapt(entity);

        _repository.Update(entity);
        await _repository.SaveChangesAsync();
    }

    public async Task Delete(Guid id)
    {
        var entity = await _repository.GetByIdAsync(id);
        if (entity == null) throw new KeyNotFoundException("Entity not found");

        _repository.Remove(entity);
        await _repository.SaveChangesAsync();
    }
}
