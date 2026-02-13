namespace IT03Backend.Entities;

public class IT03Document
{
    public int Id { get; set; }
    public string DocumentNo { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// 0 = Pending
    /// 1 = Approved
    /// 2 = Rejected
    /// </summary>
    public int Status { get; set; } = 0;

    public string? ApproveReason { get; set; }
    public string? RejectReason { get; set; }

    public DateTime CreatedDate { get; set; } = DateTime.Now;
    public DateTime? UpdatedDate { get; set; }
}
