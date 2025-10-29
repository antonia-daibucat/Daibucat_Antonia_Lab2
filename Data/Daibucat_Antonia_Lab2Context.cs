using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Daibucat_Antonia_Lab2.Models;

namespace Daibucat_Antonia_Lab2.Data
{
    public class Daibucat_Antonia_Lab2Context : DbContext
    {
        public Daibucat_Antonia_Lab2Context (DbContextOptions<Daibucat_Antonia_Lab2Context> options)
            : base(options)
        {
        }

        public DbSet<Daibucat_Antonia_Lab2.Models.Book> Book { get; set; } = default!;
        public DbSet<Daibucat_Antonia_Lab2.Models.Publisher> Publisher { get; set; } = default!;
        public DbSet<Daibucat_Antonia_Lab2.Models.Author> Author { get; set; } = default!;
        public DbSet<Daibucat_Antonia_Lab2.Models.Category> Category { get; set; } = default!;
        public DbSet<Daibucat_Antonia_Lab2.Models.Member> Member { get; set; } = default!;
        public DbSet<Daibucat_Antonia_Lab2.Models.Borrowing> Borrowing { get; set; } = default!;
    }
}
