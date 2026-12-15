using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using court200.Models;

namespace court200.Pages
{
    public class EditCaseModel : PageModel
    {
        private readonly AppDbContext _context;

        public EditCaseModel(AppDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Case CurrentCase { get; set; } = default!;

        // Этот метод срабатывает при открытии страницы (загружает данные)
        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var caseFromDb = await _context.Cases.FirstOrDefaultAsync(m => m.case_id == id);
            if (caseFromDb == null)
            {
                return NotFound();
            }
            CurrentCase = caseFromDb;
            return Page();
        }

        // Этот метод срабатывает при нажатии кнопки "Сохранить"
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.Attach(CurrentCase).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Cases.Any(e => e.case_id == CurrentCase.case_id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return RedirectToPage("./Cases");
        }
    }
}