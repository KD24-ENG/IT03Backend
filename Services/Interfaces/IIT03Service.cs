using IT03Backend.Common;
using IT03Backend.Dtos;
using IT03Backend.Entities;

namespace IT03Backend.Services;

public interface IIT03Service
{
    Task<PagedResponse<List<IT03DocumentDto>>>
        GetAllAsync(int pageNumber, int pageSize);
    Task ApproveAsync(int id, string reason);
    Task RejectAsync(int id, string reason);

}
