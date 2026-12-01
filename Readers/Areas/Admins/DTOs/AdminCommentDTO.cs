namespace Readers.Web.Areas.Admins.DTOs;

public class AdminCommentDTO
{
    public Guid Id { get; set; }
    public string Content { get; set; } = null!;
    public DateTime CreatedAt { get; set; }
    public string UserName { get; set; } = null!;
    public string UserEmail { get; set; } = null!;
    public string BookTitle { get; set; } = null!;
}
