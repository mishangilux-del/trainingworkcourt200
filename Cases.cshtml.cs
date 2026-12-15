using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using court200.Models;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc; 

namespace court200.Pages
{
    public class CasesModel : PageModel
    {
        private readonly AppDbContext _context;

        public CasesModel(AppDbContext context)
        {
            _context = context;
        }

        public IList<Case> CasesList { get; set; } = default!;

        
        public async Task OnGetAsync()
        {
            CasesList = await _context.Cases
                .Include(c => c.Jurisdiction)
                .Include(c => c.JudicialDistrict)
                .Include(c => c.CaseStatus)
                .ToListAsync();
        }

        
        public async Task<IActionResult> OnPostDeleteAsync(int id)
        {
            var caseToDelete = await _context.Cases.FindAsync(id);
            if (caseToDelete != null)
            {
                _context.Cases.Remove(caseToDelete);
                await _context.SaveChangesAsync();
            }
         
            return RedirectToPage();
        }
    }
}