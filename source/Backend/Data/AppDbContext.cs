using Microsoft.EntityFrameworkCore;
using ContactService.Models;

namespace ContactService.ApplicationDbContext
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Contact> Contacts => Set<Contact>(); 

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);

            modelBuilder.Entity<Contact>().HasData(new Contact { Id = 1, Name = "Joao Augusto", Email = "joao@mail.com", Phone = "+55 (47) 91111-0000"});
            modelBuilder.Entity<Contact>().HasData(new Contact { Id = 2, Name = "André Guilherme", Email = "andre@mail.com", Phone = "+55 (47) 92222-0000"});
            modelBuilder.Entity<Contact>().HasData(new Contact { Id = 3, Name = "Alexandre Cunha", Email = "ale@mail.com", Phone = "+55 (47) 93333-0000"});
            modelBuilder.Entity<Contact>().HasData(new Contact { Id = 4, Name = "Rafael Thomas", Email = "rafa@mail.com", Phone = "+55 (47) 99999-0000"});
            modelBuilder.Entity<Contact>().HasData(new Contact { Id = 5, Name = "Otávio Alberto", Email = "ot@mail.com", Phone = "+55 (47) 98888-0000"});
            modelBuilder.Entity<Contact>().HasData(new Contact { Id = 6, Name = "Carlos Andrade", Email = "carlos@mail.com", Phone = "+55 (47) 97777-0000"});
        }
    }
}