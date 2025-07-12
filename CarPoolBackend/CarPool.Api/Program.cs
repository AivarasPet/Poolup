using System.Text;
using System.Text.Json.Serialization;
using Carpool.Application.Handlers;
using Carpool.Application.Interfaces;
using Carpool.Application.Interfaces.Repositories;
using Carpool.Application.Interfaces.Services;
using Carpool.Application.Services;
using Carpool.Domain.DomainObjects;
using Carpool.Infrastructure.Options;
using Carpool.Infrastructure.Repositories;
using Carpool.Infrastructure.Services;
using CarPool.Api.BackgroundServices;
using CarPool.Api.HostedServices;
using CarPool.Api.Middleware;
using CarPool.Api.Options;
using CarPool.Api.SignalR;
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
using Microsoft.Extensions.Options;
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
            builder.Services.AddControllers()
                .AddJsonOptions(options =>
                {
                    // Configure enums to serialize as strings for output but accept both string and numeric input
                    options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
                });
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
            builder.Services.Configure<KafkaOptions>(builder.Configuration.GetSection("Kafka"));
            builder.Services.Configure<FacebookAppOptions>(builder.Configuration.GetSection("FacebookApp"));

            // Adding IdGen (you can also add it to appsettings if needed)
            builder.Services.AddIdGen(1);

            // Vonage
            var vonageOptions = builder.Configuration.GetSection("Vonage").Get<VonageOptions>();
            if (vonageOptions != null && !string.IsNullOrEmpty(vonageOptions.ApiKey) && !string.IsNullOrEmpty(vonageOptions.Secret))
            {
                Credentials credentials = Credentials.FromApiKeyAndSecret(
                    vonageOptions.ApiKey,
                    vonageOptions.Secret
                );
                builder.Services.AddVonageClientScoped(credentials);
            }
            else
            {
                // Add a dummy Vonage client for development
                builder.Services.AddScoped<Vonage.VonageClient>(provider => 
                    new Vonage.VonageClient(Credentials.FromApiKeyAndSecret("dummy", "dummy")));
            }

            // Memory cache
            builder.Services.AddMemoryCache();

            // Configure the DbContext
            builder.Services.AddDbContext<CarPoolDbContext>(options =>
                options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection"))
            );

            builder.Services.AddHealthChecks();

            // JWT Authentication setup
            var jwtSecretKey = builder.Configuration.GetSection("Jwt").GetValue<string>("JwtSecretKey");
            if (string.IsNullOrEmpty(jwtSecretKey))
            {
                throw new InvalidOperationException("JWT Secret Key is not configured in appsettings.json");
            }
            var key = Encoding.ASCII.GetBytes(jwtSecretKey);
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
            builder.Services.AddHttpClient();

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
            builder.Services.AddSingleton<ConversationParticipantCache>();
            builder.Services.AddScoped<IBigIntIdGenerator, BigIntIdGenerator>();
            builder.Services.AddScoped<ConversationParticipantCacheLoadHandler>();
            builder.Services.AddScoped<ILocationRepository, LocationRepository>();
            builder.Services.AddScoped<ILocationService, LocationService>();
            builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
            builder.Services.AddScoped<IUserRepository, UserRepository>();
            builder.Services.AddScoped<IUserService, UserService>();
            builder.Services.AddScoped<IUserPhotoRepository, UserPhotoRepository>();
            builder.Services.AddScoped<IUserPhotoService, UserPhotoService>();
            builder.Services.AddScoped<IUserReviewRepository, UserReviewRepository>();
            builder.Services.AddScoped<IUserReviewService, UserReviewService>();
            builder.Services.AddScoped<IUserTokenService, UserTokenService>();
            builder.Services.AddScoped<ITripService, TripService>();
            builder.Services.AddScoped<ITripReservationService, TripReservationService>();
            builder.Services.AddScoped<ICarRepository, CarRepository>();
            builder.Services.AddScoped<ICarService, CarService>();
            builder.Services.AddScoped<IMessageRepository, MessageRepository>();
            builder.Services.AddScoped<IMessageService, MessageService>();
            builder.Services.AddScoped<IConversationRepository, ConversationRepository>();
            builder.Services.AddScoped<IConversationService, ConversationService>();
            builder.Services.AddScoped<IUserVerifier, VonageUserVerifier>();
            builder.Services.AddScoped<IUserAuthCacheService, UserAuthCacheService>();
            builder.Services.AddScoped<IPhoneAuthService, AuthServiceTest>(); //todo: change to AuthService
            builder.Services.AddScoped<IFacebookGraphApiService, FacebookGraphApiService>();
            builder.Services.AddScoped<IFacebookUserService, FacebookUserService>();
            builder.Services.AddScoped<IProfilePictureService, ProfilePictureService>();
            builder.Services.AddScoped<IFacebookAuthService, FacebookTokenValidator>();
            
            // Active trip repositories
            builder.Services.AddScoped<IActiveTripRepository, ActiveTripRepository>();
            builder.Services.AddScoped<IActiveTripReservationRepository, ActiveTripReservationRepository>();
            
            // Trip archival services
            builder.Services.AddScoped<ITripArchivalRepository, TripArchivalRepository>();
            builder.Services.AddScoped<ITripArchivalService, TripArchivalService>();
            
            // Archived trip services
            builder.Services.AddScoped<IArchivedTripRepository, ArchivedTripRepository>();
            builder.Services.AddScoped<IArchivedTripService, ArchivedTripService>();
            #endregion

            // Configure trip archival options
            builder.Services.Configure<TripArchivalOptions>(
                builder.Configuration.GetSection(TripArchivalOptions.SectionName));

            // Hosted services
            builder.Services.AddHostedService<CacheLoader>();
            builder.Services.AddHostedService<MessageInserter>();
            builder.Services.AddHostedService<MessageNotificationSender>();
            
            // Add trip archival hosted service only if enabled
            var tripArchivalConfig = builder.Configuration.GetSection(TripArchivalOptions.SectionName);
            if (tripArchivalConfig.GetValue<bool>("Enabled", true))
            {
                builder.Services.AddSingleton<TripArchivalHostedService>();
                builder.Services.AddHostedService(provider => provider.GetRequiredService<TripArchivalHostedService>());
            }

            builder.Services.AddSignalR()
                .AddJsonProtocol(options =>
                {
                    // Configure enums to serialize as strings in SignalR messages
                    options.PayloadSerializerOptions.Converters.Add(new JsonStringEnumConverter());
                });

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
