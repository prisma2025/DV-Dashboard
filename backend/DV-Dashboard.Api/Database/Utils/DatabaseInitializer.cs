using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using DvDashboard.Database.Entities;
using DvDashboard.Api.Database.Entities;

namespace DvDashboard.Database.Utils;

public static class DatabaseInitializer
{
    public static async Task Initialize(IApplicationBuilder app, IConfiguration config)
    {
        using var scope = app.ApplicationServices.GetRequiredService<IServiceScopeFactory>().CreateScope();
        var provider = scope.ServiceProvider;
        var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        try
        {
            dbContext.Database.Migrate();
            Console.WriteLine("[DB init] Database Migrations applied");
        }
        catch (Exception ex)
        {
            Console.WriteLine("[DB init] Error while initializing Database:");
            Console.WriteLine(ex.ToString());
        }

        try
        {
            var _roleManager = provider.GetRequiredService<RoleManager<ApplicationRole>>();
            var _userManager = provider.GetRequiredService<UserManager<ApplicationUser>>();

            Console.WriteLine("[DB init] Seeding DB with SuperAdmin");

            var numRolesAdded = 0;
            foreach (var role in UserRoles.ToList())
            {
                if (await _roleManager.RoleExistsAsync(role)) continue;
                await _roleManager.CreateAsync(new ApplicationRole(role));
                Console.WriteLine($"[DB init] added {numRolesAdded} role");
                numRolesAdded++;
            }
            Console.WriteLine($"[DB init] {numRolesAdded} added to the Database");

            var sectionSuperAdmin = config.GetSection("SuperAdmin");
            var password = sectionSuperAdmin["Password"];
            var email = sectionSuperAdmin["Email"];

            var existingSuperAdmin = await _userManager.FindByEmailAsync(email!);
            if (existingSuperAdmin == null)
            {
                ApplicationUser superAdmin = new ApplicationUser()
                {
                    Email = email,
                    SecurityStamp = Guid.NewGuid().ToString(),
                    UserName = email,
                    Name = "Super Admin",
                    EmailConfirmed = true,
                };
                var createResult = await _userManager.CreateAsync(superAdmin, password!);
                var roleResult = await _userManager.AddToRoleAsync(superAdmin, UserRoles.Admin);

                Console.WriteLine("[DB init] SuperAdmin added to the DB");
            }
            else
            {
                Console.WriteLine("[DB init] SuperAdmin already existed");
            }

            Console.WriteLine("[DB init] Seeding Dioezesanverband data");
            var dioezesanverbandData = new List<(int Id, string Name)>
            {
                (70, "00/00/00 - DPSG Bundesverband"),
                (71, "01/00/00 - Diözesanverband Aachen"),
                (72, "02/00/00 - Diözesanverband Augsburg"),
                (73, "03/00/00 - Diözesanverband Bamberg"),
                (74, "04/00/00 - Diözesanverband Berlin"),
                (75, "05/00/00 - Diözesanverband Eichstätt"),
                (76, "06/00/00 - Diözesanverband Essen"),
                (77, "07/00/00 - Diözesanverband Freiburg"),
                (78, "08/00/00 - Diözesanverband Fulda"),
                (79, "09/00/00 - Diözesanverband Hildesheim"),
                (80, "10/00/00 - Diözesanverband Köln"),
                (81, "11/00/00 - Diözesanverband Limburg"),
                (82, "12/00/00 - Diözesanverband Mainz"),
                (83, "13/00/00 - Diözesanverband München"),
                (84, "14/00/00 - Diözesanverband Münster"),
                (85, "15/00/00 - Diözesanverband Osnabrück"),
                (86, "16/00/00 - Diözesanverband Paderborn"),
                (87, "17/00/00 - Diözesanverband Passau"),
                (88, "18/00/00 - Diözesanverband Regensburg"),
                (89, "19/00/00 - Diözesanverband Rottenburg-Stuttgart"),
                (90, "20/00/00 - Diözesanverband Speyer"),
                (91, "21/00/00 - Diözesanverband Trier"),
                (92, "22/00/00 - Diözesanverband Würzburg"),
                (93, "31/00/00 - Diözesanverband Magdeburg"),
                (94, "32/00/00 - Diözesanverband Erfurt"),
                (95, "33/00/00 - Diözesanverband Hamburg")
            };

            if (!dbContext.Dioezesanverbands.Any())
            {
                dbContext.Dioezesanverbands.AddRange(
                    dioezesanverbandData.Select(data => new Dioezesanverband { Id = data.Id, Name = data.Name })
                );
                await dbContext.SaveChangesAsync();

                Console.WriteLine("[DB init] Dioezesanverband data added");
            }
            else
            {
                Console.WriteLine("[DB init] Dioezesanverband data already exists");
            }

            Console.WriteLine("[DB init] Database initialized");
        }
        catch (Exception ex)
        {
            Console.WriteLine("[DB init] Error during initialization:");
            Console.WriteLine(ex.ToString());
        }
    }
}
