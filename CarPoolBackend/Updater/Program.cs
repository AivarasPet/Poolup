using System.Text;
using Carpool.Application.Interfaces;
using Carpool.Application.Interfaces.Repositories;
using Carpool.Application.Services;
using Infrastructure.BaseDbContexts;
using Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Updater.Configuration;
using Updater.Seed;

namespace Updater
{
    class Program
    {
        static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddControllers();
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();
            builder.Services.Configure<AppConfiguration>(builder.Configuration);
            AppConfiguration config = builder.Configuration.Get<AppConfiguration>()!;

            builder.Services.AddDbContext<CarPoolDbContext>(options =>
            {
                options.UseNpgsql(config.ConnectionString);
            });

            builder.Services.AddScoped<IUserRepository, UserRepository>();
            builder.Services.AddScoped<IUserService, UserService>();
            builder.Services.AddScoped<Seeder>();

            var key = Encoding.ASCII.GetBytes(config.JwtSecretKey);

            var app = builder.Build();

            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.MapControllers();

            app.Run();
        }
    }
}
