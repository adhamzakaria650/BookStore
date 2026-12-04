using BookStore.Data;
using Microsoft.Extensions.FileProviders;
using Scalar.AspNetCore;
using Microsoft.EntityFrameworkCore.SqlServer;
using Microsoft.EntityFrameworkCore;
using BookStore.Models;
using Microsoft.AspNetCore.Identity;
using BookStore.Utilites.DbInitializer;
using BookStore.Utilites.EmailSender;
using BookStore.Utilites.Repo;
namespace BookStore
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();

            var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")??
                throw new InvalidOperationException("Connection string 'DefaultConnection' is not found.");

            builder.Services.AddDbContext<ApplicationDbContext>(
                options => options.UseSqlServer(connectionString));
            builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
            {
                options.Lockout.MaxFailedAccessAttempts = 5;
            })
              .AddEntityFrameworkStores<ApplicationDbContext>()
              .AddDefaultTokenProviders();

            // 3. Register your DbInitializer
            builder.Services.AddScoped<IDBInitializer, DBInitializer>();
            builder.Services.AddScoped<IEmailSender, EmailSender>();
            builder.Services.AddScoped<IRepo<Book>,Repo<Book>>();
            builder.Services.AddScoped<IRepo<Category>, Repo<Category>>();
            builder.Services.AddScoped<IRepo<AuthorBook>, Repo<AuthorBook>>();
            builder.Services.AddScoped<IRepo<Cart>, Repo<Cart>>();
            builder.Services.AddScoped<IRepo<Wishlist>, Repo<Wishlist>>();
            builder.Services.AddScoped<IRepo<Author>, Repo<Author>>();
            builder.Services.AddScoped<IRepo<Publisher>, Repo<Publisher>>();
            var app = builder.Build();


            using (var scope = app.Services.CreateScope())
            {
                var dbInitializer = scope.ServiceProvider.GetRequiredService<IDBInitializer>();
                await dbInitializer.Initialize();
            }

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
                app.MapScalarApiReference();
            }

            app.UseHttpsRedirection();
                
            var uploadsPath = Path.Combine(builder.Environment.ContentRootPath, "uploads");
            if (!Directory.Exists(uploadsPath))
            {
                Directory.CreateDirectory(uploadsPath);
            }

            app.UseStaticFiles(new StaticFileOptions
            {
                FileProvider = new PhysicalFileProvider(uploadsPath),
                RequestPath = "/uploads"
            });
            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
