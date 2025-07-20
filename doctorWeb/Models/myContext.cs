using Microsoft.EntityFrameworkCore;

namespace doctorWeb.Models
{
    public class myContext:DbContext
    {
        public myContext(DbContextOptions<myContext> options):base(options) 
        {
            
        }

        
        public DbSet<Department> tbl_Departments { get; set; }
        public DbSet<Doctor> tbl_Doctor { get; set; }
        public DbSet<users> tbl_users { get; set; }

        public DbSet<Appointment> tbl_Appointment { get; set; }
        public DbSet<pharmacy> tbl_pharmacy { get; set; }
        public DbSet<medicineDosage> tbl_medicineDosage { get; set; }
        public DbSet<admin> tbl_admin { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Doctor>().
                HasOne(p => p.department).
                WithMany(p => p.doct).
                HasForeignKey(p => p.departId);
            modelBuilder.Entity<Appointment>().
              HasOne(p => p.doctors).
              WithMany(p => p.appointment_data).
              HasForeignKey(p => p.doctor_id);
        }
    }
}
