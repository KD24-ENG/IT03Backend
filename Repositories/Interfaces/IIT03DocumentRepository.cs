using IT03Backend.Entities;

namespace IT03Backend.Repositories;

public interface IIT03DocumentRepository
{
    Task<List<IT03Document>> GetAllAsync();
    Task<IT03Document?> GetByIdAsync(int id);
    Task SaveAsync();
    Task<(List<IT03Document>, int totalRecords)>GetPagedAsync(int pageNumber, int pageSize);

}
