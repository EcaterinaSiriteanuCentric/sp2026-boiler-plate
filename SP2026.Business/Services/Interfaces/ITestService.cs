using SP2026.Business.Models;

namespace SP2026.Business.Services.Interfaces;

public interface ITestService
{
    Task<IEnumerable<TestModelDto>> GetAll();

    Task<TestModelDto> GetById(Guid id);

    Task Create(TestModelDto model);

    Task Update(Guid id, TestModelDto model);

    Task Delete(Guid id);
}
