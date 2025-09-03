using Aplication.Interfaces.UnitsOfWork;
using Aplication.Services;
using Aplication.ServicesInterfaces;
using Aplication.UsesCases.Auth;
using Aplication.UsesCases.CustomerManagement;
using Aplication.UsesCases.DepartureManagement;
using Aplication.UsesCases.Register;
using Aplication.UsesCases.ReservationManagement;
using Aplication.UsesCases.Services;
using Aplication.UsesCases.ServicesManagement;
using Aplication.UsesCases.SupplierManagement;
using Aplication.UsesCases.User_Management;
using Domain.Entities.UserData;
using Domain.Interfaces.Repositories.Departures;
using Domain.Interfaces.Repositories.Generics;
using Domain.Interfaces.Repositories.PersonalData;
using Domain.Interfaces.Repositories.ServicesData;
using Domain.Interfaces.Repositories.Suppliers;
using Domain.Interfaces.Repositories.UserData;
using Infraestruture.Data;
using Infrastructure.Repositories.Departures;
using Infrastructure.Repositories.Generics;
using Infrastructure.Repositories.PersonalData;
using Infrastructure.Repositories.Services;
using Infrastructure.Repositories.Suppliers;
using Infrastructure.Repositories.UserData;
using Infrastructure.Services;
using Infrastructure.UnitsOfWork;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System;
using System.Text;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("LocalConnection"), b => b.MigrationsAssembly("Infrastructure")));

builder.Services.AddTransient<DataBaseSeeder>();


builder.Services.AddIdentity<User, Role>(options =>
{
    options.Password.RequiredLength = 6;
    options.Password.RequireDigit = false;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireLowercase = false;
    options.Password.RequireUppercase = false;
    options.SignIn.RequireConfirmedEmail = false;
})
.AddEntityFrameworkStores<AppDbContext>()
.AddDefaultTokenProviders();


builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));


//JWT service
builder.Services.AddScoped<ITokenService, JwtTokenService>();

//File service
builder.Services.AddScoped<IFileStorageService, LocalFileStorageService>();

//Db unit of work
builder.Services.AddScoped<IDbContextUnitOfWork, DbContextUnitOfWork>();


//UserData
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IRoleRepository, RoleRepository>();


//PersonalData

builder.Services.AddScoped<IPersonRepository, PersonRepository>();
builder.Services.AddScoped<ICountryRepository, CountryRepository>();
builder.Services.AddScoped<IAddressRepository, AddressRepository>();
builder.Services.AddScoped<ICityRepository, CityRepository>();
builder.Services.AddScoped<IEmailRepository, EmailRepository>();
builder.Services.AddScoped<IPhoneRepository, PhoneRepository>();
builder.Services.AddScoped<ICustomerRepository, CustomerRepository>();

// Add services to the container.
builder.Services.AddScoped<IPhotoRepository, PhotoRepository>();
builder.Services.AddScoped<IReviewRepository, ReviewRepository>();
builder.Services.AddScoped<IServiceCompositionRepository, ServiceCompositionRepository>();
builder.Services.AddScoped<ITourServiceRepository, TourServiceRepository>();
builder.Services.AddScoped<ITourServiceTypeRepository, TourServiceTypeRepository>();

// Supplier
builder.Services.AddScoped<ISupplierContactRepository, SupplierContactRepository>();
builder.Services.AddScoped<ISupplierRepository, SupplierRepository>();
builder.Services.AddScoped<ISupplierTypeRepository, SupplierTypeRepository>();

// DeparturesData
builder.Services.AddScoped<IAttendanceRepository, AttendanceRepository>();
builder.Services.AddScoped<IDepartureCompositionRepository, DepartureCompositionRepository>();
builder.Services.AddScoped<IDepartureRepository, DepartureRepository>();
builder.Services.AddScoped<IPaymentRepository, PaymentRepository>();
builder.Services.AddScoped<IReservationRepository, ReservationRepository>();

//UseCases
//UserManagement
builder.Services.AddScoped<RegisterByAdminUseCase>();
builder.Services.AddScoped<RegisterUserUseCase>();
builder.Services.AddScoped<GetUsersUseCase>();
builder.Services.AddScoped<ResetPasswordUseCase>();
builder.Services.AddScoped<RerolUserUseCase>();
builder.Services.AddScoped<ChangeActiveUserFieldUseCase>();

//ServicesManagement
builder.Services.AddScoped<CreateTourServiceUseCase>();
builder.Services.AddScoped<GetServicesUseCase>();
builder.Services.AddScoped<DeleteServiceUseCase>();
builder.Services.AddScoped<LimitedUpdateServiceUseCase>();

builder.Services.AddScoped<CreatePhotoUseCase>();
builder.Services.AddScoped<DeletePhotoUseCase>();
builder.Services.AddScoped<GetPhotosOfServiceUseCase>();
builder.Services.AddScoped<UpdatePhotoUseCase>();

builder.Services.AddScoped<GetSupplierByManagerUseCase>();

//DeparturesManagement
builder.Services.AddScoped<CreateDepartureUseCase>();
builder.Services.AddScoped<DeleteDepartureUseCase>();
builder.Services.AddScoped<GetDeparturesOfServiceUseCase>();
builder.Services.AddScoped<UpdateDepartureUseCase>();

//ProvidersSuppliers
builder.Services.AddScoped<CreateSupplierUseCase>();
builder.Services.AddScoped<GetSuppliersUseCase>();
builder.Services.AddScoped<GetSupplierByIdUseCase>();
builder.Services.AddScoped<UpdateSupplierUseCase>();
builder.Services.AddScoped<DeleteSupplierUseCase>();
builder.Services.AddScoped<CreateSupplierContactUseCase>();
builder.Services.AddScoped<UpdateSupplierContactUseCase>();
builder.Services.AddScoped<DeleteSupplierContactUseCase>();

//ReservationManagement
builder.Services.AddScoped<CreateReservationUseCase>();
builder.Services.AddScoped<UpdateReservationUseCase>();
builder.Services.AddScoped<CancelReservationUseCase>();
builder.Services.AddScoped<ManageAttendanceUseCase>();
builder.Services.AddScoped<GetReservationByIdUseCase>();
builder.Services.AddScoped<GetAllReservationsUseCase>();

//CustomerController
builder.Services.AddScoped<RegisterCustomerUseCase>();
builder.Services.AddScoped<UpdateCustomerProfileUseCase>();
builder.Services.AddScoped<GetCustomerDetailsUseCase>();

//ServicesManagement
builder.Services.AddScoped<LoginUseCase>();
builder.Services.AddScoped<LogoutUseCase>();
//AuthUseCases
builder.Services.AddScoped<LoginUseCase>();
builder.Services.AddScoped<LogoutUseCase>();

//Reviews
builder.Services.AddScoped<CreateReviewUseCase>();



builder.Services.AddControllers().AddJsonOptions(x => x.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles);
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    // Definir esquema de seguridad para JWT
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Ingrese 'Bearer' seguido del token JWT. Ejemplo: 'Bearer eyJhbGciOi...'"
    });

    // Requerir JWT para todos los endpoints
    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
            },
            Array.Empty<string>()
        }
    });
});


var jwtSettings = builder.Configuration.GetSection("Jwt");
var key = Encoding.UTF8.GetBytes(jwtSettings["Key"]!);

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = jwtSettings["Issuer"],
        ValidAudience = jwtSettings["Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(key),
        ClockSkew = TimeSpan.Zero
    };
});

builder.Services.AddAuthorization();

var app = builder.Build();

//Database seeder
var scopedFactory = app.Services.GetService<IServiceScopeFactory>();
using var scope = scopedFactory!.CreateScope();
var seeder = scope.ServiceProvider.GetService<DataBaseSeeder>();
seeder!.SeedAsync().Wait();

app.UseStaticFiles();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseCors(x => x
    .AllowAnyMethod()
    .AllowAnyHeader()
    .SetIsOriginAllowed(origin => true)
    .AllowCredentials());

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.Run();
