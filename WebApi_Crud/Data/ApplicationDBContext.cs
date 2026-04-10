using Microsoft.EntityFrameworkCore;
using WebApi_CRUD.Model.Entities;

namespace WebApi_CRUD.Data
{
    public class ApplicationDBContext : DbContext
    {
        public ApplicationDBContext(DbContextOptions options) : base(options)
        {

        }

        public DbSet<Employee> Employees { get; set; }
    }
}
