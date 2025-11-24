using Microsoft.EntityFrameworkCore;
using TallerProgramacion.web.Data.Entities;

namespace TallerProgramacion.web.Data
{
    public class DataContext: DbContext
    {
        public DataContext(DbContextOptions<DataContext> options) : base(options)
        {
        }
        public DbSet<TaskList> TasksList { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

        }
    }
}
