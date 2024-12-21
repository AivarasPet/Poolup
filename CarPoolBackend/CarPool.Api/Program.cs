using System.Text;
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

namespace InquiryAPI
{
    class Program
    {
        static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Registering services
            builder.Services.AddControllers();
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();
            builder.Services.Configure<AppConfiguration>(builder.Configuration);

            // Configuring AppSettings and adding to DI container
            AppConfiguration config = builder.Configuration.Get<AppConfiguration>();
            if (config == null)
                throw new InvalidOperationException(
                    "AppConfiguration is missing in configuration."
                );
            builder.Services.AddSingleton<AppConfiguration>(config);

            // Adding IdGen (you can also add it to appsettings if needed)
            builder.Services.AddIdGen(1);

            // Configure the DbContext
            builder.Services.AddDbContext<CarPoolDbContext>(options =>
                options.UseNpgsql(config.ConnectionString)
            );

            builder.Services.AddHealthChecks();

            // JWT Authentication setup
            var key = Encoding.ASCII.GetBytes(config.JwtSecretKey);
            builder
                .Services.AddAuthentication(options =>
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
                        ValidateAudience = false,
                    };
                });

            // Registering Services and Repositories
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

            // Development environment setup
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            // Use Cors if configured
            app.UseCors(policy => policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());

            // Enabling HTTPS Redirection
            app.UseHttpsRedirection();

            // Routing and Authentication Middleware
            app.UseRouting();
            app.UseAuthentication();
            app.UseAuthorization();
            app.UseWebSockets();
            app.UseUserIdMiddleware();
            app.UseErrorHandlingMiddleware();

            // Mapping Controllers
            app.MapControllers();

            // Health Checks
            app.UseHealthChecks("/health");

            // Apply migrations on startup
            using (var scope = app.Services.CreateScope())
            {
                var dbContext = scope.ServiceProvider.GetRequiredService<CarPoolDbContext>();
                dbContext.Database.Migrate();
            }

            // Run the application
            app.Run();
        }
    }
}
