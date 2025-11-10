using Microsoft.EntityFrameworkCore;
using CRUD.Models;
namespace CRUD.Data
{
    public class CRUDDbContext : DbContext
    {
        public CRUDDbContext(DbContextOptions<CRUDDbContext> options) : base(options)
        {
        }
        public DbSet<Item> Items { get; set; }
    }
}
