using ECommerce.Domain.Contracts;
using ECommerce.Infrastucture.Identity.Data;
using ECommerce.Infrastucture.Identity.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Infrastucture.Data.DataSeeding
{
    public class IdentityDataSeeder : IDataSeeder
    {
        private readonly StoreIdentityDbContext _dbContext;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public IdentityDataSeeder(StoreIdentityDbContext dbContext ,
                                  UserManager<ApplicationUser> userManager ,
                                  RoleManager<IdentityRole> roleManager)
        {
            _dbContext = dbContext;
            _userManager = userManager;
            _roleManager = roleManager;
        }
        public async Task SeedDataAsync(CancellationToken ct = default)
        {
            try
            {
                var pendingMigrations = await _dbContext.Database.GetPendingMigrationsAsync(ct);
                if (pendingMigrations.Any())
                    await _dbContext.Database.MigrateAsync(ct); //Update Database
                if (!await _roleManager.Roles.AnyAsync(ct))
                {
                    await _roleManager.CreateAsync(new IdentityRole("Admin"));
                    await _roleManager.CreateAsync(new IdentityRole("SuperAdmin"));
                }
                if (!await _userManager.Users.AnyAsync(ct))
                {
                    var admin = new ApplicationUser()
                    {
                        DisplayName = "MonaMohamed",
                        Email = "Mona123@gmail.com",
                        UserName = "Mona_123",
                        PhoneNumber = "012207419680",
                    };

                    var createdResult = await _userManager.CreateAsync(admin, "P@ssw0rd");
                    if (createdResult.Succeeded)
                    {
                        await _userManager.AddToRoleAsync(admin, "SuperAdmin");
                    }
                    else
                    {
                        Console.WriteLine("Cannot Assign Role To User!");
                    }
                }

            }
            catch (Exception ex)
            {

                Console.WriteLine(ex.Message); 
            }        
        }
    }
}
