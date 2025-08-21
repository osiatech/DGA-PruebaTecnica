

using Infraestructure.PruebaTecnica1.Context;
using InversionOfControl.PruebaTecnica1.Dependencies;


namespace API.PruebaTecnica1
{
    public class Program
    {
        public static void Main(string[] args)
        {

            var builder = WebApplication.CreateBuilder(args);


            //Add services to the container
            builder.Services.AddControllers();
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();


            var connectionStrings = builder.Configuration.GetConnectionString("PruebaTecnica1Context");
            builder.Services.AddSqlServer<PruebaTecnica1Context>(connectionStrings);


            //Project dependencies
            builder.Services.AddClienteDependency();
            builder.Services.AddClienteDependency();


            var app = builder.Build();


            // Configure the HTTP request pipeline
            app.UseHttpsRedirection();
            app.UseAuthorization();
            app.MapControllers();


            if(app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }    


            app.Run();
        }
    }
}



