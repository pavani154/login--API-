using Microsoft.EntityFrameworkCore;
namespace login.Model
{
    public class ApploginContext:DbContext
    {
        public ApploginContext(DbContextOptions <ApploginContext> options) : base(options) { }
        public DbSet<loginfo> login { get; set; }
    }
}
