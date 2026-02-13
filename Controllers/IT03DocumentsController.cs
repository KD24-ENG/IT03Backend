using IT03Backend.Common;
using IT03Backend.Dtos;
using IT03Backend.Services;
using Microsoft.AspNetCore.Mvc;

namespace IT03Backend.Controllers;

[ApiController]
[Route("api/it03")]
public class IT03DocumentsController : ControllerBase
{
    private readonly IIT03Service _service;

    public IT03DocumentsController(IIT03Service service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10)
    {
        var result = await _service.GetAllAsync(pageNumber, pageSize);
        return Ok(result);
    }

    [HttpPost("{id}/approve")]
    public async Task<IActionResult> Approve(int id, UpdateStatusRequest request)
    {
        await _service.ApproveAsync(id, request.Reason);

        return Ok(ApiResponse<string>
            .SuccessResponse("Approved successfully"));
    }

    [HttpPost("{id}/reject")]
    public async Task<IActionResult> Reject(int id, UpdateStatusRequest request)
    {
        await _service.RejectAsync(id, request.Reason);

        return Ok(ApiResponse<string>
            .SuccessResponse("Rejected successfully"));
    }
}
