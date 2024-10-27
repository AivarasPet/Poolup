using Carpool.Application.Interfaces;
using Carpool.Application.Interfaces.Repositories;
using Carpool.Application.Services;
using Carpool.Infrastructure.Repositories;
using IdGen.DependencyInjection;
using Infrastructure.BaseDbContexts;
using Infrastructure.Repositories;
using InquiryAPI.Configuration;
using InquiryAPI.Middleware;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace InquiryAPI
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
            builder.Services.AddSingleton<AppConfiguration>(config);
            builder.Services.AddIdGen(1); // TODO: add it to appsettings

            builder.Services.AddDbContext<CarPoolDbContext>(options =>
            {
                options.UseNpgsql(config.ConnectionString);
            });

            var key = Encoding.ASCII.GetBytes(config.JwtSecretKey);

            builder.Services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(options =>
            {
                options.RequireHttpsMetadata = false;
                options.SaveToken = true;
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(key),
                    ValidateIssuer = false,
                    ValidateAudience = false
                };
            });

            builder.Services.AddDbContext<CarPoolDbContext>(options =>
                options.UseNpgsql(config.ConnectionString));

            #region Services and Repositories
            builder.Services.AddScoped<IUserRepository, UserRepository>();
            builder.Services.AddScoped<IUserService, UserService>();
            builder.Services.AddScoped<IUserTokenService, UserTokenService>();
            builder.Services.AddScoped<ITripRepository, TripRepository>();
            builder.Services.AddScoped<ITripService, TripService>();
            builder.Services.AddScoped<ITripReservationRepository, TripReservationRepository>();
            builder.Services.AddScoped<ITripReservationService, TripReservationService>();
            builder.Services.AddScoped<ICarRepository, CarRepository>();
            builder.Services.AddScoped<ICarService, CarService>();
            builder.Services.AddScoped<IMessageRepository, MessageRepository>();
            builder.Services.AddScoped<IMessageService, MessageService>();
            builder.Services.AddScoped<IConversationRepository, ConversationRepository>();
            builder.Services.AddScoped<IConversationService, ConversationService>();
            #endregion

            var app = builder.Build();

            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseCors();

            app.UseHttpsRedirection();

            app.UseRouting();

            app.UseAuthentication();
            app.UseAuthorization();
            app.UseWebSockets();
            app.UseUserIdMiddleware();
            app.UseErrorHandlingMiddleware();

            app.MapControllers();

            using (IServiceScope scope = app.Services.CreateScope())
            {
                IServiceProvider services = scope.ServiceProvider;
                CarPoolDbContext dbContext = services.GetRequiredService<CarPoolDbContext>();
                dbContext.Database.Migrate();
            }

            app.Run();
        }
    }
}