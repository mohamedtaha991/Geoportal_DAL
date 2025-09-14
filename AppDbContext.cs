using Microsoft.EntityFrameworkCore;
namespace DAL
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
    : base(options)
        { }

        public DbSet<User> Users { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<Attachementes_Type> Attachementes_Types { get; set; }
        public DbSet<Attachementes_Class> Attachementes_Classes { get; set; }
        public DbSet<Attachement> Attachementes { get; set; }
        public DbSet<Branche_Name> Branche_Name { get; set; }
        public DbSet<Region_Name> Region_Names { get; set; }
        public DbSet<Urban_Area_Status> Urban_Area_Statuses { get; set; }
        public DbSet<Urban_Space_Status> Urban_Space_Statuses { get; set; }
        public DbSet<Realstate_Evaution_Status> Realstate_Evaution_Statuses { get; set; }
        public DbSet<Amputation_Status> Amputation_Statuses { get; set; }
        public DbSet<Surveying_Status> Surveying_Statuses { get; set; }
        public DbSet<Ownership_Document_Type> Ownership_Document_Types { get; set; }
        public DbSet<Parcel_Ownership> Parcel_Ownershipes { get; set; }
        public DbSet<Execution_Status> Execution_Statuses { get; set; }
        public DbSet<Parcel_Status> Parcel_Statuses { get; set; }
        public DbSet<LandUse> LandUses { get; set; }
        public DbSet<City_Name> City_Names { get; set; }
        public DbSet<Investement> Investement { get; set; }
        public DbSet<Logins> Logins { get; set; }
        public DbSet<LogInTracking> LogInTracking { get; set; }
        public DbSet<Accounts_Requestes> Accounts_Requeste{ get; set; }
        protected override void OnModelCreating(ModelBuilder builder)
        {
            builder.Entity<User>()
                .HasIndex(u => u.Name)
                .IsUnique();




        }
    }
}
