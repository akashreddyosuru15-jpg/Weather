using System.Data.Entity;

namespace Weather.Entity
{
    public class AppDbContext : DbContext
    {
        public AppDbContext() : base("name=AppDbContext")
        {
        }

        public DbSet<WeatherEntity> Weathers { get; set; }
        public DbSet<DeletedModifiedWeather> DeletedModifiedWeathers { get; set; }

        public DbSet<DeletedModifiedUnit> DeletedModifiedUnits { get; set; }
        public DbSet<DeleteModifiedUser> DeleteModifiedUsers { get; set; }

        public DbSet<UserEntity> Users { get; set; }


        public DbSet<UnitEntity> Units { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Entity<WeatherEntity>()
                .Property(w => w.WeatherId)
                .IsRequired();


            modelBuilder.Entity<UserEntity>()
               .HasIndex(u => u.LoginId)
               .IsUnique();

            base.OnModelCreating(modelBuilder);

        }

    }
}
