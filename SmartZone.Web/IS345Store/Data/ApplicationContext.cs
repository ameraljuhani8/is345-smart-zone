using Microsoft.EntityFrameworkCore;
using IS345Store.Models;

namespace IS345Store.Data
{
    public class ApplicationContext : DbContext
    {
        public ApplicationContext(DbContextOptions<ApplicationContext> options)
            : base(options)
        {
        }

        public DbSet<usersaccounts> usersaccounts { get; set; }
        public DbSet<customer> customer { get; set; }
        public DbSet<items> items { get; set; }
        public DbSet<orders> orders { get; set; }
        public DbSet<orderline> orderline { get; set; }

        [Keyless]
        public class ReportItem
        {
            public string? custname { get; set; }
            public int total { get; set; }
        }

        public DbSet<ReportItem> report { get; set; }
    }
}