using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Daibucat_Antonia_Lab2.Data;
using Daibucat_Antonia_Lab2.Models;

namespace Daibucat_Antonia_Lab2.Pages.Books
{
    public class DetailsModel : PageModel
    {
        private readonly Daibucat_Antonia_Lab2.Data.Daibucat_Antonia_Lab2Context _context;

        public DetailsModel(Daibucat_Antonia_Lab2.Data.Daibucat_Antonia_Lab2Context context)
        {
            _context = context;
        }
       

        public Book Book { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            
            if (id == null)
            {
                return NotFound();
            }


            var book = await _context.Book           //adaugat de mine
                       .Include(b => b.Publisher)
                       .Include(b => b.Author)
                       .Include(b => b.BookCategories)
                       .ThenInclude(b => b.Category)
                       .AsNoTracking()
                       .OrderBy(b => b.Title)
                       .FirstOrDefaultAsync(m => m.ID == id);       //pana aici 


            if (book == null)
            {
                return NotFound();
            }
            else
            {
                Book = book;
            }
            return Page();
        }
    }
}
