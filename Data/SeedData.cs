using IT03Backend.Entities;

namespace IT03Backend.Data;

public static class SeedData
{
    public static void Initialize(AppDbContext db)
    {
        if (db.IT03Documents.Any())
            return;

        db.IT03Documents.AddRange(
            new IT03Document
            {
                DocumentNo = "IT03-001",
                Title = "Request Notebook for Developer",
                Status = 0
            },
            new IT03Document
            {
                DocumentNo = "IT03-002",
                Title = "Request Monitor 27 inch",
                Status = 1,
                ApproveReason = "Approved for productivity improvement",
                UpdatedDate = DateTime.Now
            },
            new IT03Document
            {
                DocumentNo = "IT03-003",
                Title = "Request VPN Access",
                Status = 2,
                RejectReason = "Insufficient business justification",
                UpdatedDate = DateTime.Now
            },
            new IT03Document
            {
                DocumentNo = "IT03-004",
                Title = "Request Wireless Mouse",
                Status = 0
            },
            new IT03Document
            {
                DocumentNo = "IT03-005",
                Title = "Request Mechanical Keyboard",
                Status = 0
            },
            new IT03Document
            {
                DocumentNo = "IT03-006",
                Title = "Request Adobe License",
                Status = 1,
                ApproveReason = "Design team required",
                UpdatedDate = DateTime.Now
            },
            new IT03Document
            {
                DocumentNo = "IT03-007",
                Title = "Request External Harddisk",
                Status = 2,
                RejectReason = "Budget exceeded",
                UpdatedDate = DateTime.Now
            },
            new IT03Document
            {
                DocumentNo = "IT03-008",
                Title = "Request Docking Station",
                Status = 0
            },
            new IT03Document
            {
                DocumentNo = "IT03-009",
                Title = "Request Dual Monitor Setup",
                Status = 1,
                ApproveReason = "Required for analysis work",
                UpdatedDate = DateTime.Now
            },
            new IT03Document
            {
                DocumentNo = "IT03-010",
                Title = "Request New Email Account",
                Status = 0
            },
            new IT03Document
            {
                DocumentNo = "IT03-011",
                Title = "Request VPN Upgrade",
                Status = 2,
                RejectReason = "Policy restriction",
                UpdatedDate = DateTime.Now
            },
            new IT03Document
            {
                DocumentNo = "IT03-012",
                Title = "Request Laptop RAM Upgrade",
                Status = 1,
                ApproveReason = "Performance issue",
                UpdatedDate = DateTime.Now
            },
            new IT03Document
            {
                DocumentNo = "IT03-013",
                Title = "Request Printer Access",
                Status = 0
            }
        );

        db.SaveChanges();
    }
}
