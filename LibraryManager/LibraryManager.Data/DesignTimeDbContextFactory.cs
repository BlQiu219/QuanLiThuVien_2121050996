using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace LibraryManager.Data
{
    public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<LibraryContext>
    {
        public LibraryContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<LibraryContext>();

            // ⚙️ Kết nối database, có thể đổi nếu cần
            optionsBuilder.UseSqlServer(
                "Server=(localdb)\\mssqllocaldb;Database=LibraryManagerDb;Trusted_Connection=True;");

            return new LibraryContext(optionsBuilder.Options);
        }
    }
}
