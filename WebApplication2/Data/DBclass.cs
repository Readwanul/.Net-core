using Microsoft.EntityFrameworkCore;
using WebApplication2.Models;
namespace WebApplication2.Data
{
    public class DBclass : DbContext
    {
        public DBclass(DbContextOptions<DBclass> options) : base(options)
        {
        }

        public DbSet<Person> Persons { get; set; }

    }
}
