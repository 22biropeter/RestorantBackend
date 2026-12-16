
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using IdentityTest.Data;
using IdentityTest.Models.Identity;

namespace IdentityTest
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddControllers();
            builder.Services.AddOpenApi();
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen(options =>
            {
                options.CustomSchemaIds(type => type.FullName?.Replace('+', '.') ?? type.Name);
            });

            builder.Services.AddDbContext<RestorantDbContext>(options =>
                options.UseSqlite(builder.Configuration.GetConnectionString("RestorantDbConnection")));

            builder.Services.AddTransient<IEmailSender<User>, NoOpEmailSender>();

            builder.Services.AddIdentityApiEndpoints<User>(options =>
            {
                

                if (builder.Environment.IsDevelopment())
                {
                    options.SignIn.RequireConfirmedEmail = false;

                    options.Password.RequireDigit = false;
                    options.Password.RequireLowercase = false;
                    options.Password.RequireUppercase = false;
                    options.Password.RequireNonAlphanumeric = false;
                    options.Password.RequiredLength = 3;
                }
                else
                {
                    options.SignIn.RequireConfirmedEmail = true;

                    options.Password.RequireDigit = true;
                    options.Password.RequireLowercase = true;
                    options.Password.RequireUppercase = true;
                    options.Password.RequireNonAlphanumeric = true;
                    options.Password.RequiredLength = 8;
                }
                
            })
            .AddRoles<IdentityRole>()
            .AddEntityFrameworkStores<RestorantDbContext>();

            builder.Services.AddSingleton<TimeProvider>(TimeProvider.System);
            builder.Services.AddDataProtection();

            builder.Services.AddCors(options =>
            {
                options.AddPolicy("AllowAll", policy =>
                {
                    policy
                        .AllowAnyOrigin()
                        .AllowAnyHeader()
                        .AllowAnyMethod();
                });
            });

            var app = builder.Build();

            if (app.Environment.IsDevelopment())
            {
                const string adminEmail = "admin@admin.com";
                const string adminRole = "Admin";

                using var scope = app.Services.CreateScope();

                var roleManager = scope.ServiceProvider
                    .GetRequiredService<RoleManager<IdentityRole>>();

                var userManager = scope.ServiceProvider
                    .GetRequiredService<UserManager<User>>();

                // Ensure Admin role exists
                if (!await roleManager.RoleExistsAsync(adminRole))
                {
                    EnsureIdentityOperationSucceeded(
                        await roleManager.CreateAsync(new IdentityRole(adminRole)));
                }

                var admins = await userManager.Users
                    .Where(user => user.NormalizedEmail == adminEmail.ToUpperInvariant())
                    .ToListAsync();

                foreach (var admin in admins)
                {
                    if (!await userManager.IsInRoleAsync(admin, adminRole))
                    {
                        EnsureIdentityOperationSucceeded(
                            await userManager.AddToRoleAsync(admin, adminRole));
                    }
                }
            }

            app.UseAuthentication();
            app.UseAuthorization();

            app.MapIdentityApi<User>();

            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();
            app.UseCors("AllowAll");
            app.MapControllers();

            app.Run();
        }

        private static void EnsureIdentityOperationSucceeded(IdentityResult result)
        {
            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(error => error.Description));
                throw new InvalidOperationException($"Admin user setup failed: {errors}");
            }
        }
    }
}
