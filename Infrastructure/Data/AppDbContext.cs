using Domain.Entities.PersonalData;
using Domain.Entities.UserData;
using Domain.Entities.ServicesData;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Domain.Entities.SuppliersData;
using Domain.Entities.DeparturesData;
using Microsoft.AspNetCore.Identity;

namespace Infraestruture.Data
{
    public class AppDbContext : IdentityDbContext<User, Role, Guid>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        // DbSets PersonalData
        public DbSet<Country> Countries { get; set; } = null!;
        public DbSet<City> Cities { get; set; } = null!;
        public DbSet<Person> People { get; set; } = null!;
        public DbSet<Phone> Phones { get; set; } = null!;
        public DbSet<Email> Emails { get; set; } = null!;
        public DbSet<Address> Addresses { get; set; } = null!;
        public DbSet<Customer> Customers { get; set; } = null!;

        // DbSets Turismo
        public DbSet<TourServiceType> TourServiceTypes { get; set; } = null!;
        public DbSet<TourService> TourServices { get; set; } = null!;
        public DbSet<Photo> Photos { get; set; } = null!;
        public DbSet<Review> Reviews { get; set; } = null!;
        public DbSet<ServiceComposition> ServiceCompositions { get; set; } = null!;

        // DbSets Business
        public DbSet<SupplierType> SupplierTypes { get; set; } = null!;
        public DbSet<Supplier> Suppliers { get; set; } = null!;
        public DbSet<SupplierContact> SupplierContacts { get; set; } = null!;

        // DbSets Reservas / Pagos / Asistencias / Salidas
        public DbSet<Reservation> Reservations { get; set; } = null!;
        public DbSet<Payment> Payments { get; set; } = null!;
        public DbSet<Attendance> Attendances { get; set; } = null!;
        public DbSet<Departure> Departures { get; set; } = null!;
        public DbSet<DepartureComposition> DepartureCompositions { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Índices únicos
            modelBuilder.Entity<Person>()
                .HasIndex(p => p.IdentificationDocument)
                .IsUnique();

            modelBuilder.Entity<ServiceComposition>()
                .HasIndex(sc => new { sc.ServiceId, sc.SubserviceId, sc.DayOrder, sc.Order })
                .IsUnique();

            // Relaciones ServiceComposition (self relation)
            modelBuilder.Entity<ServiceComposition>()
                .HasOne(sc => sc.Service)
                .WithMany(s => s.ServiceCompositions)
                .HasForeignKey(sc => sc.ServiceId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ServiceComposition>()
                .HasOne(sc => sc.Subservice)
                .WithMany()
                .HasForeignKey(sc => sc.SubserviceId)
                .OnDelete(DeleteBehavior.Restrict);

            // Relaciones Reservation -> Customer / Departure
            modelBuilder.Entity<Reservation>()
                .HasOne(r => r.Customer)
                .WithMany()
                .HasForeignKey(r => r.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Reservation>()
                .HasOne(r => r.Departure)
                .WithMany(d => d.Reservations)
                .HasForeignKey(r => r.DepartureId)
                .OnDelete(DeleteBehavior.Restrict);

            // Relaciones Payment -> Reservation
            modelBuilder.Entity<Payment>()
                .HasOne(p => p.Reservation)
                .WithMany(r => r.Payments)
                .HasForeignKey(p => p.ReservationId)
                .OnDelete(DeleteBehavior.Cascade);

            // Relaciones Attendance -> Reservation / Customer
            modelBuilder.Entity<Attendance>()
                .HasOne(a => a.Reservation)
                .WithMany(r => r.Attendances)
                .HasForeignKey(a => a.ReservationId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Attendance>()
                .HasOne(a => a.Customer)
                .WithMany()
                .HasForeignKey(a => a.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);

            // Relaciones Departure -> TourService
            //modelBuilder.Entity<Departure>()
            //    .HasOne(d => d.TourService)
            //    .WithMany(ts => ts.DeparturesData)
            //    .HasForeignKey(d => d.TourServiceId)
            //    .OnDelete(DeleteBehavior.Restrict);

            // Relaciones DepartureComposition (self relation con Departure)

            modelBuilder.Entity<DepartureComposition>()
                .HasOne(dc => dc.Departure)
                .WithMany(d => d.DepartureCompositions)
                .HasForeignKey(dc => dc.DepartureId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<DepartureComposition>()
                .HasOne(dc => dc.SubDeparture)
                .WithMany()
                .HasForeignKey(dc => dc.SubDepartureId)
                .OnDelete(DeleteBehavior.Restrict);

            // PersonalData relaciones
            modelBuilder.Entity<Phone>()
                .HasOne(p => p.Person)
                .WithMany(pe => pe.Phones)
                .HasForeignKey(p => p.PersonId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Email>()
                .HasOne(e => e.Person)
                .WithMany(pe => pe.Emails)
                .HasForeignKey(e => e.PersonId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Address>()
                .HasOne(a => a.Person)
                .WithMany(pe => pe.Addresses)
                .HasForeignKey(a => a.PersonId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Address>()
                .HasOne(a => a.City)
                .WithMany(c => c.Addresses)
                .HasForeignKey(a => a.CityId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<User>()
                .HasOne(u => u.Person)
                .WithMany()
                .HasForeignKey(u => u.PersonId)
                .OnDelete(DeleteBehavior.Restrict);



            // Filtros globales para soft-delete (IsActive)
            modelBuilder.Entity<TourServiceType>().HasQueryFilter(tst => tst.IsActive);
            modelBuilder.Entity<TourService>().HasQueryFilter(ts => ts.IsActive);
            modelBuilder.Entity<Photo>().HasQueryFilter(p => p.IsActive);
            modelBuilder.Entity<Review>().HasQueryFilter(r => r.IsActive);
            modelBuilder.Entity<ServiceComposition>().HasQueryFilter(sc => sc.IsActive);
            modelBuilder.Entity<Customer>().HasQueryFilter(c => c.IsActive);
            modelBuilder.Entity<SupplierType>().HasQueryFilter(st => st.IsActive);
            modelBuilder.Entity<Supplier>().HasQueryFilter(s => s.IsActive);
            modelBuilder.Entity<SupplierContact>().HasQueryFilter(sc => sc.IsActive);
            modelBuilder.Entity<Reservation>().HasQueryFilter(r => r.IsActive);
            modelBuilder.Entity<Payment>().HasQueryFilter(p => p.IsActive);
            modelBuilder.Entity<Attendance>().HasQueryFilter(a => a.IsActive);
            modelBuilder.Entity<Departure>().HasQueryFilter(d => d.IsActive);
            modelBuilder.Entity<DepartureComposition>().HasQueryFilter(dc => dc.IsActive);

        }
    }
}
