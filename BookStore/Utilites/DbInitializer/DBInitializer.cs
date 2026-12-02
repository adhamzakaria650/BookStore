using BookStore.Data;
using BookStore.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace BookStore.Utilites.DbInitializer
{
    public class DBInitializer : IDBInitializer
    {
        private readonly ApplicationDbContext _context;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly UserManager<ApplicationUser> _userManager;
        public DBInitializer(ApplicationDbContext DbContext, RoleManager<IdentityRole> roleManager, UserManager<ApplicationUser> userManager)
        {
            _context = DbContext;
            _roleManager = roleManager;
            _userManager = userManager;
        }

        public async Task Initialize()
        {
            if (_context.Database.GetPendingMigrations().Any())
            {
                _context.Database.Migrate();
            }
            if (!_context.Roles.Any())
            {
                await _roleManager.CreateAsync(new IdentityRole { Name = CD.ADMIN_ROLE });
                await _roleManager.CreateAsync(new IdentityRole { Name = CD.CUSTOMER_ROLE });
                await _roleManager.CreateAsync(new IdentityRole { Name = CD.SUPER_ADMIN_ROLE });
                await _roleManager.CreateAsync(new IdentityRole { Name = CD.EMPLOYEE_ROLE });

                ApplicationUser user = new ApplicationUser()
                {
                    UserName = "SuperAdmin",
                    Email = "SuperAdmin@test.com",
                    EmailConfirmed = true,
                    FirstName = "adham",
                    LastName = "Zakaria"
                };

                await _userManager.CreateAsync(user, "SuperAdmin@123");
                await _userManager.AddToRoleAsync(user, CD.SUPER_ADMIN_ROLE);
            }
        }
    }
}
