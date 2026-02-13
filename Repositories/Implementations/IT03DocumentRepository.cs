using IT03Backend.Data;
using IT03Backend.Entities;
using Microsoft.EntityFrameworkCore;

namespace IT03Backend.Repositories;

public class IT03DocumentRepository : IIT03DocumentRepository
{
    private readonly AppDbContext _db;

    public IT03DocumentRepository(AppDbContext db)
    {
        _db = db;
    }

    public Task<List<IT03Document>> GetAllAsync()
        => _db.IT03Documents
              .OrderByDescending(x => x.CreatedDate)
              .ToListAsync();

    public Task<IT03Document?> GetByIdAsync(int id)
        => _db.IT03Documents.FirstOrDefaultAsync(x => x.Id == id);

    public Task SaveAsync()
        => _db.SaveChangesAsync();

    public async Task<(List<IT03Document>, int totalRecords)>
    GetPagedAsync(int pageNumber, int pageSize)
    {
        var query = _db.IT03Documents
            .OrderByDescending(x => x.CreatedDate);

        var total = await query.CountAsync();

        var data = await query
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (data, total);
    }
}
