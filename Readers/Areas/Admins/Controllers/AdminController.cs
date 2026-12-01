using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Readers.Data;
using Readers.Data.DataModels;
using Readers.Web.Areas.Admins.DTOs;

namespace Readers.Web.Areas.Admins.Controllers;

[Area("Admins")]
[Authorize(Roles = "Admin")]
public class AdminController(ApplicationDbContext context) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        List<AdminCommentDTO> comments = await context.Comments
            .AsNoTracking()
            .OrderByDescending(comment => comment.CreatedAt)
            .Select(comment => new AdminCommentDTO
            {
                Id = comment.Id,
                Content = comment.Content,
                CreatedAt = comment.CreatedAt,
                UserName = comment.User.UserTypedName ?? comment.User.UserName ?? "Unknown",
                UserEmail = comment.User.Email ?? string.Empty,
                BookTitle = comment.Book.Title
            })
            .ToListAsync();

        return View(comments);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(Guid id)
    {
        Comment? comment = await context.Comments.FindAsync(id);
        if (comment == null)
        {
            return NotFound();
        }

        context.Comments.Remove(comment);
        await context.SaveChangesAsync();

        TempData["AdminMessage"] = "Comment deleted.";
        return RedirectToAction(nameof(Index));
    }
}
