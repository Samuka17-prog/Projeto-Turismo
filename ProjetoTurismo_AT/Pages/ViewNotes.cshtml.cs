using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ProjetoTurismo_AT.Models;

namespace ProjetoTurismo_AT.Pages
{
    public class ViewNotesModel : PageModel
    {
        private readonly IWebHostEnvironment _environment;
        private readonly string _filesPath;

        public ViewNotesModel(IWebHostEnvironment environment)
        {
            _environment = environment;
            _filesPath = Path.Combine(_environment.WebRootPath, "files");
        }
        public List<string> FileNames { get; set; } = new List<string>();
        public string? NoteContent { get; set; }
        public string? SelectedFile { get; set; }

        [BindProperty]
        public NoteInputModel Input { get; set; }

        public void OnGet(string? fileName)
        {
            if (!Directory.Exists(_filesPath))
            {
                Directory.CreateDirectory(_filesPath);
            }

            FileNames = Directory.GetFiles(_filesPath, "*.txt")
                                 .Select(Path.GetFileName)
                                 .ToList();

            if (!string.IsNullOrEmpty(fileName))
            {
                var filePath = Path.Combine(_filesPath, fileName);

                if (System.IO.File.Exists(filePath))
                {
                    SelectedFile = fileName;
                    NoteContent = System.IO.File.ReadAllText(filePath);
                }
            }
        }
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                OnGet(null);
                return Page();
            }

            var filePath = Path.Combine(_filesPath, $"{Input.FileName}.txt");

            await System.IO.File.WriteAllTextAsync(filePath, Input.Content);

            return RedirectToPage();
        }
    }
}