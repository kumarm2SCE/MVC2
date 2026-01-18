using Microsoft.EntityFrameworkCore;
using MVC2.Models.Entities;

namespace MVC2.DataBase
{
    public class DBClass : DbContext
    {
        public DBClass(DbContextOptions<DBClass> options): base(options)
        {
            
        }

        public DbSet<Student> Students{  get; set; }
    }
}
