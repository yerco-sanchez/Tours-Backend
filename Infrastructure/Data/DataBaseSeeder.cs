using Domain.Entities.DeparturesData;
using Domain.Entities.PersonalData;
using Domain.Entities.ServicesData;
using Domain.Entities.SuppliersData;
using Domain.Entities.UserData;
using Infraestruture.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

public class DataBaseSeeder
{
    private readonly AppDbContext _context;
    private readonly UserManager<User> _userManager;
    private readonly RoleManager<Role> _roleManager;

    public DataBaseSeeder(
        AppDbContext context,
        UserManager<User> userManager,
        RoleManager<Role> roleManager)
    {
        _context = context;
        _userManager = userManager;
        _roleManager = roleManager;
    }

    public async Task SeedAsync()
    {
        await _context.Database.EnsureCreatedAsync();

        await SeedCountriesAsync();
        await SeedCitiesAsync();
        await SeedSupplierTypesAsync();
        await SeedTourServiceTypesAsync();

        await SeedRolesAsync();
        await SeedUsersAsync();

        await SeedCustomersAsync();
        await SeedSuppliersAsync();
        await SeedTourServicesAsync();
        await SeedDeparturesAsync();
        await SeedReservationsAsync();
        await SeedPaymentsAsync();
        await SeedAttendancesAsync();
    }

    private async Task SeedCountriesAsync()
    {
        if (!await _context.Countries.AnyAsync())
        {
            _context.Countries.AddRange(
                new Country { Name = "Bolivia" },
                new Country { Name = "Argentina" },
                new Country { Name = "Chile" }
            );
            await _context.SaveChangesAsync();
        }
    }

    private async Task SeedCitiesAsync()
    {
        if (!await _context.Cities.AnyAsync())
        {
            var bolivia = await _context.Countries.FirstAsync(c => c.Name == "Bolivia");
            _context.Cities.AddRange(
                new City { Name = "La Paz", CountryId = bolivia.Id },
                new City { Name = "Cochabamba", CountryId = bolivia.Id },
                new City { Name = "Santa Cruz", CountryId = bolivia.Id }
            );
            await _context.SaveChangesAsync();
        }
    }

    private async Task SeedSupplierTypesAsync()
    {
        if (!await _context.SupplierTypes.AnyAsync())
        {
            _context.SupplierTypes.AddRange(
                new SupplierType { Name = "Agencia de Viajes", Description = "Agencia formal" },
                new SupplierType { Name = "Operador Turístico", Description = "Tour operador" }
            );
            await _context.SaveChangesAsync();
        }
    }

    private async Task SeedTourServiceTypesAsync()
    {
        if (!await _context.TourServiceTypes.AnyAsync())
        {
            _context.TourServiceTypes.AddRange(
                new TourServiceType { Name = "Transporte", Description = "Servicios de transporte" },
                new TourServiceType { Name = "Alojamiento", Description = "Hoteles y hostales" },
                new TourServiceType { Name = "Tour Guiado", Description = "Recorridos turísticos" }
            );
            await _context.SaveChangesAsync();
        }
    }

    private async Task SeedRolesAsync()
    {
        string[] roles = { "Administrador", "Proveedor", "Cliente" };

        foreach (var roleName in roles)
        {
            if (!await _roleManager.RoleExistsAsync(roleName))
            {
                var role = new Role
                {
                    Name = roleName,
                    Description = $"Rol de {roleName}"
                };
                await _roleManager.CreateAsync(role);
            }
        }
    }

    private async Task SeedUsersAsync()
    {
        await EnsureUserWithRoleAsync("admin@demo.com", "Admin123!", "Administrador",
            new Person
            {
                IdentificationDocument = "00000001",
                FirstNames = "Yerco",
                PaternalLastName = "Sánchez",
                MaternalLastName = "Pizarro",
                DateOfBirth = new DateTime(1990, 1, 1),
                Gender = "Masculino",
            });

        await EnsureUserWithRoleAsync("proveedor@demo.com", "Proveedor123!", "Proveedor",
            new Person
            {
                IdentificationDocument = "00000002",
                FirstNames = "Yerco",
                PaternalLastName = "Sánchez",
                MaternalLastName = "Proveedor",
                DateOfBirth = new DateTime(1990, 1, 1),
                Gender = "Masculino",
            });

        await EnsureUserWithRoleAsync("cliente@demo.com", "Cliente123!", "Cliente",
            new Person
            {
                IdentificationDocument = "00000003",
                FirstNames = "Yerco",
                PaternalLastName = "Sánchez",
                MaternalLastName = "Cliente",
                DateOfBirth = new DateTime(1990, 1, 1),
                Gender = "Masculino",
            });
    }

    private async Task EnsureUserWithRoleAsync(string email, string password, string roleName, Person person)
    {
        var existingUser = await _userManager.FindByNameAsync(email);
        if (existingUser != null) return;

        _context.People.Add(person);
        await _context.SaveChangesAsync();

        var user = new User
        {
            UserName = email,
            Email = email,
            EmailConfirmed = true,
            IsActive = true,
            PersonId = person.Id
        };

        var result = await _userManager.CreateAsync(user, password);
        if (!result.Succeeded)
        {
            throw new Exception($"Error creando usuario {email}: {string.Join(", ", result.Errors.Select(e => e.Description))}");
        }

        await _userManager.AddToRoleAsync(user, roleName);
    }

    private async Task SeedCustomersAsync()
    {
        if (!await _context.Customers.AnyAsync())
        {
            var person = await _context.People.FirstAsync(p => p.IdentificationDocument == "00000003");
            _context.Customers.Add(new Customer { PersonId = person.Id, Remarks = "Cliente inicial" });
            await _context.SaveChangesAsync();
        }
    }

    private async Task SeedSuppliersAsync()
    {
        if (!await _context.Suppliers.AnyAsync())
        {
            var tipo = await _context.SupplierTypes.FirstAsync();
            _context.Suppliers.Add(new Supplier { Name = "Proveedor Demo", SupplierTypeId = tipo.Id, TaxId = "SUP-123", Status = "Activo" });
            await _context.SaveChangesAsync();
        }
    }

    private async Task SeedTourServicesAsync()
    {
        if (!await _context.TourServices.AnyAsync())
        {
            var tipo = await _context.TourServiceTypes.FirstAsync(t => t.Name == "Tour Guiado");
            var proveedor = await _context.Suppliers.FirstAsync();
            _context.TourServices.Add(new TourService { Name = "City Tour La Paz", TourServiceTypeId = tipo.Id, SupplierId = proveedor.Id, Description = "Tour guiado por la ciudad", Location = "La Paz" });
            await _context.SaveChangesAsync();
        }
    }

    private async Task SeedDeparturesAsync()
    {
        if (!await _context.Departures.AnyAsync())
        {
            var servicio = await _context.TourServices.FirstAsync();
            _context.Departures.Add(new Departure { TourServiceId = servicio.Id, StartDate = DateTime.UtcNow.AddDays(7), EndDate = DateTime.UtcNow.AddDays(10), MaxCapacity = 20, Price = 150, Status = "Disponible" });
            await _context.SaveChangesAsync();
        }
    }

    private async Task SeedReservationsAsync()
    {
        if (!await _context.Reservations.AnyAsync())
        {
            var cliente = await _context.Customers.FirstAsync();
            var departure = await _context.Departures.FirstAsync();
            _context.Reservations.Add(new Reservation { CustomerId = cliente.Id, DepartureId = departure.Id, ReservationDate = DateTime.UtcNow, PeopleCount = 2, TotalPrice = 300, Status = "Confirmada" });
            await _context.SaveChangesAsync();
        }
    }

    private async Task SeedPaymentsAsync()
    {
        if (!await _context.Payments.AnyAsync())
        {
            var reserva = await _context.Reservations.FirstAsync();
            _context.Payments.Add(new Payment { ReservationId = reserva.Id, Date = DateTime.UtcNow, Amount = reserva.TotalPrice, Concept = "Pago completo", Status = "Pagado" });
            await _context.SaveChangesAsync();
        }
    }

    private async Task SeedAttendancesAsync()
    {
        if (!await _context.Attendances.AnyAsync())
        {
            var cliente = await _context.Customers.FirstAsync();
            var reserva = await _context.Reservations.FirstAsync();
            _context.Attendances.Add(new Attendance { CustomerId = cliente.Id, ReservationId = reserva.Id, Remarks = "Asistencia confirmada" });
            await _context.SaveChangesAsync();
        }
    }
}