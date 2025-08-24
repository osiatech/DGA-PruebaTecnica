

using Infraestructure.PruebaTecnica1.Context;
using InversionOfControl.PruebaTecnica1.Dependencies;
using Microsoft.EntityFrameworkCore;

namespace Frotend.PruebaTecnica1
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            //var connectionStrings = builder.Configuration.GetConnectionString("PruebaTecnica1Context");


            // Add services to the container.
            builder.Services.AddControllersWithViews();


            // Agregar dependencias del contexto // NOTE: This part should be added in the IoC
            builder.Services.AddDbContext<PruebaTecnica1Context>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("PruebaTecnica1Context")));


            // Project dependencies
            builder.Services.AddClienteDependency();
            builder.Services.AddProductoDependency();


            var app = builder.Build();


            // Configure the HTTP request pipeline.
            if(!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }


            app.UseHttpsRedirection();

            app.UseStaticFiles();


            app.UseRouting();

            app.UseAuthorization();


            app.MapControllerRoute
            (
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}"
            );

            app.Run();

        }
    }
}