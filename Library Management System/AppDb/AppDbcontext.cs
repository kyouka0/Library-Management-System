using Library_Management_System.Models;
using Microsoft.EntityFrameworkCore;

namespace Library_Management_System.AppDb
{
    public class AppDbcontext : DbContext
    {
        public AppDbcontext(DbContextOptions options) : base (options) { }
        
        public DbSet<User> Users { get; set; }
        public DbSet<Book> Books { get; set; }
        public DbSet<MembershipCard> MembershipCards { get; set; }
    }
}
