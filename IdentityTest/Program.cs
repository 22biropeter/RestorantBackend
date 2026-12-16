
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
                using var scope = app.Services.CreateScope();
                var dbContext = scope.ServiceProvider.GetRequiredService<RestorantDbContext>();
                var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
                var userManager = scope.ServiceProvider.GetRequiredService<UserManager<User>>();

                var adminUsers = await dbContext.Users
                    .Where(user => user.NormalizedEmail == "ADMIN@ADMIN.COM")
                    .OrderBy(user => user.Id)
                    .ToListAsync();

                if (adminUsers.Count > 1)
                {
                    dbContext.Users.RemoveRange(adminUsers.Skip(1));
                    await dbContext.SaveChangesAsync();
                }

                if (!await roleManager.RoleExistsAsync("Admin"))
                {
                    await roleManager.CreateAsync(new IdentityRole("Admin"));
                }

                var admin = await userManager.FindByEmailAsync("admin@admin.com");

                if (admin == null)
                {
                    admin = new User
                    {
                        UserName = "admin",
                        Email = "admin@admin.com",
                        EmailConfirmed = true,
                        PhoneNumberConfirmed = true,
                    };
                    var createResult = await userManager.CreateAsync(admin, "admin");
                    EnsureIdentityOperationSucceeded(createResult);
                }

                if (admin != null && !await userManager.IsInRoleAsync(admin, "Admin"))
                {
                    await userManager.AddToRoleAsync(admin, "Admin");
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
