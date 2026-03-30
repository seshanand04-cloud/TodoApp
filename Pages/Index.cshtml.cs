using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace TodoApp.Pages;

public class IndexModel : PageModel
{
    // Remove static — make it a normal list
    public List<string> Tasks { get; set; } = new List<string>();

    [BindProperty]
    public string TaskName { get; set; } = "";

    public void OnGet()
    {
        // Load tasks from session
        Tasks = HttpContext.Session.GetString("tasks")?
            .Split(",", StringSplitOptions.RemoveEmptyEntries)
            .ToList() ?? new List<string>();
    }

    public IActionResult OnPost()
    {
        // Load existing tasks
        Tasks = HttpContext.Session.GetString("tasks")?
            .Split(",", StringSplitOptions.RemoveEmptyEntries)
            .ToList() ?? new List<string>();

        // Add new task
        if (!string.IsNullOrEmpty(TaskName))
        {
            Tasks.Add(TaskName);
            // Save back to session
            HttpContext.Session.SetString("tasks", string.Join(",", Tasks));
        }

        return RedirectToPage();
    }
}