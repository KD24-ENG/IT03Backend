using IT03Backend.Common;
using IT03Backend.Dtos;
using IT03Backend.Repositories;

namespace IT03Backend.Services;

public class IT03Service : IIT03Service
{
    private readonly IIT03DocumentRepository _repo;
    private readonly ILogger<IT03Service> _logger;

    public IT03Service(IIT03DocumentRepository repo, ILogger<IT03Service> logger)
    {
        _repo = repo;
        _logger = logger;
    }

    public async Task<PagedResponse<List<IT03DocumentDto>>>
        GetAllAsync(int pageNumber, int pageSize)
    {
        var query = (await _repo.GetAllAsync())
            .OrderByDescending(x => x.CreatedDate);

        var total = query.Count();

        var data = query
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToList();

        var mapped = data.Select(x => new IT03DocumentDto(
            x.Id,
            x.DocumentNo,
            x.Title,
            x.Status,
            x.ApproveReason,
            x.RejectReason,
            x.CreatedDate,
            x.UpdatedDate
        )).ToList();

        return PagedResponse<List<IT03DocumentDto>>
            .Create(mapped, pageNumber, pageSize, total);
    }

    public async Task ApproveAsync(int id, string reason)
    {
        _logger.LogInformation("Approve document {DocumentId}", id);

        var doc = await _repo.GetByIdAsync(id)
                  ?? throw new Exception("Document not found.");

        if (doc.Status != 0)
            throw new Exception("Document already processed.");

        if (string.IsNullOrWhiteSpace(reason))
            throw new Exception("Approve reason is required.");

        doc.Status = 1;
        doc.ApproveReason = reason;
        doc.RejectReason = null;
        doc.UpdatedDate = DateTime.Now;

        await _repo.SaveAsync();
    }

    public async Task RejectAsync(int id, string reason)
    {
        _logger.LogInformation("Reject document {DocumentId}", id);

        var doc = await _repo.GetByIdAsync(id)
                  ?? throw new Exception("Document not found.");

        if (doc.Status != 0)
            throw new Exception("Document already processed.");

        if (string.IsNullOrWhiteSpace(reason))
            throw new Exception("Reject reason is required.");

        doc.Status = 2;
        doc.RejectReason = reason;
        doc.ApproveReason = null;
        doc.UpdatedDate = DateTime.Now;

        await _repo.SaveAsync();
    }
}
