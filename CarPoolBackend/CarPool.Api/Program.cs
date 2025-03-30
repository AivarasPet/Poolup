using System.Text;
using CarPool.Api.BackgroundServices;
using CarPool.Api.HostedServices;
using CarPool.Api.Middleware;
using CarPool.Api.Options;
using CarPool.Api.SignalR;
using Carpool.Application.Handlers;
using Carpool.Application.Interfaces;
using Carpool.Application.Interfaces.Handlers;
using Carpool.Application.Interfaces.Repositories;
using Carpool.Application.Interfaces.Services;
using Carpool.Application.Services;
using Carpool.Domain.DomainObjects;
using Carpool.Infrastructure.Options;
using Carpool.Infrastructure.Repositories;
using Carpool.Infrastructure.Services;
using Confluent.Kafka;
using IdGen.DependencyInjection;
using Infrastructure.BaseDbContexts;
using Infrastructure.Repositories;
using InquiryAPI.Middleware;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Serilog;
using Vonage.Extensions;
using Vonage.Request;

namespace CarPool
{
    class Program
    {
        static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Registering services
            builder.Services.AddControllers();
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen(options =>
            {
                options.SwaggerDoc("v1", new OpenApiInfo { Title = "My API", Version = "v1" });

                // Add JWT Bearer authentication definition
                options.AddSecurityDefinition(
                    "Bearer",
                    new OpenApiSecurityScheme
                    {
                        Description =
                            "JWT Authorization header using the Bearer scheme. Example: \"Authorization: Bearer {token}\"",
                        Name = "Authorization",
                        In = ParameterLocation.Header,
                        Type = SecuritySchemeType.ApiKey,
                        BearerFormat = "JWT",
                    }
                );

                // Add security requirement to apply to all endpoints
                options.AddSecurityRequirement(
                    new OpenApiSecurityRequirement
                    {
                        {
                            new OpenApiSecurityScheme
                            {
                                Reference = new OpenApiReference
                                {
                                    Type = ReferenceType.SecurityScheme,
                                    Id = "Bearer",
                                },
                            },
                            new string[] { }
                        },
                    }
                );
            });

            // Read Serilog settings from configuration
            builder.Host.UseSerilog(
                (context, config) => config.ReadFrom.Configuration(context.Configuration)
            );

            builder.Services.Configure<VonageOptions>(builder.Configuration.GetSection("Vonage"));
            builder.Services.Configure<JwtOptions>(builder.Configuration.GetSection("Jwt"));
            builder.Services.Configure<GoogleMapsOptions>(
                builder.Configuration.GetSection("GoogleMaps")
            );
            builder.Services.Configure<KafkaOptions>(builder.Configuration.GetSection("Kafka"));

            // Adding IdGen (you can also add it to appsettings if needed)
            builder.Services.AddIdGen(1);

            // Vonage
            var vonageOptions = builder.Configuration.GetSection("Vonage").Get<VonageOptions>()!;
            Credentials credentials = Credentials.FromApiKeyAndSecret(
                vonageOptions.ApiKey,
                vonageOptions.Secret
            );
            builder.Services.AddVonageClientScoped(credentials);

            // Memory cache
            builder.Services.AddMemoryCache();

            // Configure the DbContext
            builder.Services.AddDbContext<CarPoolDbContext>(options =>
                options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection"))
            );

            builder.Services.AddHealthChecks();

            // JWT Authentication setup
            var key = Encoding.ASCII.GetBytes(
                builder.Configuration.GetSection("Jwt").GetValue<string>("JwtSecretKey")!
            );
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

            builder.Services.AddHttpClient("GoogleMaps");

            var kafkaOptions = builder.Configuration.GetSection("Kafka").Get<KafkaOptions>()!;
            var config = new ProducerConfig { BootstrapServers = kafkaOptions.BootstrapServers };

            builder.Services.AddScoped<IExternalEventProducer<Message>>(provider =>
            {
                var logger = provider.GetRequiredService<ILogger<KafkaEventProducer<Message>>>();
                return new KafkaEventProducer<Message>(config, logger);
            });

            // Registering Services and Repositories
            #region Services and Repositories
            builder.Services.AddSingleton<IWebCache, WebCache>();
            builder.Services.AddSingleton<IUserIdProvider, SignalRUserIdProvider>();
            builder.Services.AddSingleton<LocationPredictionQueue>();
            builder.Services.AddSingleton<ConversationParticipantCache>();
            builder.Services.AddScoped<IBigIntIdGenerator, BigIntIdGenerator>();
            builder.Services.AddScoped<IMapsClient, GoogleMapsClient>();
            builder.Services.AddScoped<
                IMapsApiResponseCacheService,
                GoogleMapsResponseCacheService
            >();
            builder.Services.AddScoped<MapsApiPredictionCacheLoadHandler>();
            builder.Services.AddScoped<ConversationParticipantCacheLoadHandler>();
            builder.Services.AddScoped<ILocationRepository, LocationRepository>();
            builder.Services.AddScoped<ILocationService, LocationService>();
            builder.Services.AddScoped<
                ILocationPredictionInsertHandler,
                LocationPredictionInsertHandler
            >();
            builder.Services.AddScoped<
                ILocationPredictionRepository,
                LocationPredictionRepository
            >();
            builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
            builder.Services.AddScoped<IUserRepository, UserRepository>();
            builder.Services.AddScoped<IUserService, UserService>();
            builder.Services.AddScoped<IUserPhotoRepository, UserPhotoRepository>();
            builder.Services.AddScoped<IUserPhotoService, UserPhotoService>();
            builder.Services.AddScoped<IUserReviewRepository, UserReviewRepository>();
            builder.Services.AddScoped<IUserReviewService, UserReviewService>();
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
            builder.Services.AddScoped<IUserVerifier, VonageUserVerifier>();
            builder.Services.AddScoped<IUserAuthCacheService, UserAuthCacheService>();
            builder.Services.AddScoped<IAuthService, AuthServiceTest>(); //todo: change to AuthService
            #endregion

            builder.Services.AddHostedService<CacheLoader>();
            builder.Services.AddHostedService<BatchInserter>();
            builder.Services.AddHostedService<MessageInserter>();
            builder.Services.AddHostedService<MessageNotificationSender>();

            builder.Services.AddSignalR();

            var app = builder.Build();

            // Development environment setup
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            // Enabling HTTPS Redirection
            app.UseHttpsRedirection();

            // Routing and Authentication Middleware
            app.UseRouting();
            app.UseAuthentication();
            app.UseAuthorization();
            app.UseWebSockets();
            app.UseUserIdMiddleware();

            // Register signal R hub
            app.MapHub<NotifyHub>("/notify");

            // Mapping Controllers
            app.MapControllers();

            // Hide exception details in production
            //if (!app.Environment.IsDevelopment())
            //{
            app.UseMiddleware<GlobalExceptionMiddleware>();
            //}

            // Health Checks
            app.UseHealthChecks("/health");

            // Apply migrations on startup
            using (var scope = app.Services.CreateScope())
            {
                var dbContext = scope.ServiceProvider.GetRequiredService<CarPoolDbContext>();
                dbContext.Database.Migrate();

                var webCache = scope.ServiceProvider.GetRequiredService<IWebCache>();
                await webCache.Reset();
            }

            // Run the application
            app.Run();
        }
    }
}
