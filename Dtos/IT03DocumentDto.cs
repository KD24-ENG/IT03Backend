namespace IT03Backend.Dtos;

public record IT03DocumentDto(
    int Id,
    string DocumentNo,
    string Title,
    int Status,
    string? ApproveReason,
    string? RejectReason,
    DateTime CreatedDate,
    DateTime? UpdatedDate
);
