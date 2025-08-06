using CURDOperation_InRazorPages.DAL;
using CURDOperation_InRazorPages.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CURDOperation_InRazorPages.Pages.Book
{
    public class createModel : PageModel
    {
        private readonly MyAppDbContext _context;
public createModel(MyAppDbContext context)
        {
            _context = context;
        }

        public IActionResult OnGet()
        {
            return Page();
        }

        [BindProperty]
        public Books Books { get; set; } = default;

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.Books.Add(Books);
            await _context.SaveChangesAsync();
            return RedirectToPage("./Index");
        }
    }
}
