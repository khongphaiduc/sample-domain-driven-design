using Domain_Driven_Design.Application.Interface;
using Domain_Driven_Design.Domain.Interface;
using Domain_Driven_Design.Infastructure.DbcontextTemparary;
using Domain_Driven_Design.Infastructure.Repositoties;
using Microsoft.EntityFrameworkCore;

namespace Domain_Driven_Design
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();

            builder.Services.AddDbContext<DomainDrivenDesinContext>(option =>
            {
                option.UseSqlServer("Data Source=PHAMTRUNGDUC\\SQLEXPRESS;Initial Catalog=domain_driven_desin;Persist Security Info=True;User ID=sa;Password=123;Trust Server Certificate=True");
            });


            builder.Services.AddScoped<IProductRepository, ProductRepository>();
            builder.Services.AddScoped<ICreateNewProduct, CreateNewProduct>();


            var app = builder.Build();

            // Configure the HTTP request pipeline.

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
