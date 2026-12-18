using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SmartMall.API.Data;
using SmartMall.API.Models;
using SmartMall.API.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using Microsoft.AspNetCore.DataProtection;

namespace SmartMall.API
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllers();
           


            builder.Services.AddCors(options =>
{
    options.AddPolicy("SmartMallFrontend", policy =>
    {
        policy.WithOrigins(
            "http://localhost:5173",
            "http://172.30.212.123:5173",
             "http://localhost:5175",
            "http://10.19.46.1:5173",
            "http://10.155.106.1:5173"
        )
        .AllowAnyHeader()
        .AllowAnyMethod();
    });
});


            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();

            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen(options =>
            {
                options.SwaggerDoc("v1", new OpenApiInfo
                {
                    Title = "SmartMall API",
                    Version = "v1",
                    Description = "SmartMall Backend API"
                });

                options.AddSecurityDefinition("Bearer",
                    new OpenApiSecurityScheme
                    {
                        Name = "Authorization",
                        Type = SecuritySchemeType.Http,
                        Scheme = "bearer",
                        BearerFormat = "JWT",
                        In = ParameterLocation.Header,
                        Description = "Enter your JWT access token."
                    });

                options.AddSecurityRequirement(document =>
                    new OpenApiSecurityRequirement
                    {
            {
                new OpenApiSecuritySchemeReference(
                    "Bearer", document),
                new List<string>()
            }
                    });
            });

            // Updated DbContext with Automatic Retries for transient network failures
            builder.Services.AddDbContext<SmartMall.API.Data.AppDbContext>(options =>
                options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection"),
                    npgsqlOptionsAction: sqlOptions =>
                    {
                        sqlOptions.EnableRetryOnFailure(
                            maxRetryCount: 5,
                            maxRetryDelay: TimeSpan.FromSeconds(10),
                            errorCodesToAdd: null);
                    }));

            //new admin database
            builder.Services.AddDbContext<AdminDbContext>(options =>
            {
                var connectionString =
                    builder.Configuration.GetConnectionString(
                        "AdminConnection")
                    ?? throw new InvalidOperationException(
                        "AdminConnection is not configured.");

                options.UseNpgsql(
                    connectionString,
                    npgsqlOptionsAction: sqlOptions =>
                    {
                        sqlOptions.EnableRetryOnFailure(
                            maxRetryCount: 5,
                            maxRetryDelay: TimeSpan.FromSeconds(10),
                            errorCodesToAdd: null);
                    });
            });
            builder.Services.AddDataProtection();

            // ASP.NET CORE IDENTITY
            builder.Services.AddIdentityCore<ApplicationUser>(
               options =>
               {
                   // Password settings
                   options.Password.RequiredLength = 8;

                   options.Password.RequireDigit = true;

                   options.Password.RequireUppercase = true;

                   options.Password.RequireLowercase = true;

                   options.Password.RequireNonAlphanumeric = true;


                   // User settings
                   options.User.RequireUniqueEmail = true;


                   // Account lockout settings
                   options.Lockout.AllowedForNewUsers = true;

                   options.Lockout.MaxFailedAccessAttempts = 5;

                   options.Lockout.DefaultLockoutTimeSpan =
                       TimeSpan.FromMinutes(5);
               })
               .AddRoles<IdentityRole>()
               .AddEntityFrameworkStores<AdminDbContext>()
               .AddDefaultTokenProviders();

            builder.Services.AddScoped<SearchService>();
            builder.Services.AddHttpClient();
            


            // Admin Authentication Services
            builder.Services.AddScoped<TokenService>();
            builder.Services.AddScoped<AuthService>();
            builder.Services.AddScoped<AdminUserService>();
            builder.Services.AddScoped<DashboardService>();
            builder.Services.AddScoped<CategoryService>();
            builder.Services.AddScoped<ShopService>();
            builder.Services.AddScoped<FoodDiningService>();
            builder.Services.AddScoped<EntertainmentService>();
            builder.Services.AddScoped<FacilityService>();
            // Image Storage Service
            builder.Services.AddHttpClient<ImageStorageService>();

            // JWT Authentication Configuration

            var jwtKey = builder.Configuration["Jwt:Key"];

            var jwtIssuer = builder.Configuration["Jwt:Issuer"];

            var jwtAudience = builder.Configuration["Jwt:Audience"];

            if (!string.IsNullOrWhiteSpace(jwtKey))
            {
                var keyBytes = Convert.FromBase64String(jwtKey);

                if (keyBytes.Length < 32)
                {
                    throw new InvalidOperationException(
                        "JWT key must contain at least 32 bytes.");
                }

                builder.Services.AddAuthentication(
                    JwtBearerDefaults.AuthenticationScheme)

                   .AddJwtBearer(options =>
                   {
                       options.TokenValidationParameters =
                           new TokenValidationParameters
                           {
                               ValidateIssuer = true,

                               ValidateAudience = true,

                               ValidateLifetime = true,

                               ValidateIssuerSigningKey = true,

                               ValidIssuer = jwtIssuer,

                               ValidAudience = jwtAudience,

                               IssuerSigningKey =
                                   new SymmetricSecurityKey(keyBytes),

                               ClockSkew = TimeSpan.Zero
                           };

                       // Check whether the admin account is active
                       options.Events = new JwtBearerEvents
                       {
                           OnTokenValidated = async context =>
                           {
                               var userManager = context.HttpContext
                                   .RequestServices
                                   .GetRequiredService<UserManager<ApplicationUser>>();

                               var userId = context.Principal?
                                   .FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?
                                   .Value;

                               if (string.IsNullOrWhiteSpace(userId))
                               {
                                   context.Fail("Invalid user.");
                                   return;
                               }

                               var user = await userManager.FindByIdAsync(userId);

                               if (user == null || !user.IsActive)
                               {
                                   context.Fail(
                                       "Account is inactive or does not exist.");

                                   return;
                               }
                           }
                       };
                   });
            }
            else
            {
                builder.Services.AddAuthentication();
            }

            builder.Services.AddAuthorization();
            var app = builder.Build();

            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
            }

            if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}
            app.UseCors("SmartMallFrontend");

            app.UseAuthentication();

            app.UseAuthorization();

            app.MapControllers();

            app.MapGet("/api/health", () =>
            {
                return Results.Ok(new { status = "SmartMall API is running" });
            });

            if (args.Contains("--seed-admin"))
            {
                using var scope = app.Services.CreateScope();

                await AdminDbSeeder.SeedRolesAsync(
                    scope.ServiceProvider);

                await AdminDbSeeder.SeedOwnerAsync(
                    scope.ServiceProvider);

                Console.WriteLine("Admin seeding completed.");

                return;
            }

            await app.RunAsync();
        }
    }
}