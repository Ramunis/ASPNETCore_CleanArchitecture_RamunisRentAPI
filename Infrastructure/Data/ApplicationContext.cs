using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;


namespace Infrastructure.Data
{
    public class ApplicationContext : DbContext
    {
        public DbSet<User> Users { get; set; } = null!;
        public DbSet<UserProfile> UserProfiles { get; set; } = null!;
        public DbSet<Servics> Servics { get; set; } = null!;
        public DbSet<Districts> Districts { get; set; } = null!;

        public DbSet<Contracts> Contracts { get; set; } = null!;

        public ApplicationContext(DbContextOptions<ApplicationContext> options)
       : base(options)
        {
            Database.EnsureCreated();   // создаем базу данных при первом обращении
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Servics>().HasData(
                    new Servics { Id = 1, Servic = "Аренда" },
                    new Servics { Id = 2, Servic = "Краткосрочная Аренда" }
            );

            modelBuilder.Entity<Districts>().HasData(
                    new Districts { Id = 1, District = "Ленинский район" },
                    new Districts { Id = 2, District = "Фрунзенский район" },
                    new Districts { Id = 3, District = "Первомайский район" },
                    new Districts { Id = 4, District = "Первореченский район" },
                    new Districts { Id = 5, District = "Советский район" },
                    new Districts { Id = 6, District = "Остров Русский" },
                    new Districts { Id = 7, District = "г Артём" }
            );
        }
    }
}
