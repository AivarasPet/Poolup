using System.Text;
using System.Text.Json.Serialization;
using Carpool.Application.Handlers;
using Carpool.Application.Interfaces;
using Carpool.Application.Interfaces.Services;
using Carpool.Application.Services;
using Carpool.Infrastructure.Options;
using Carpool.Infrastructure.Services;
using CarPool.Api.Extensions;
using CarPool.Api.Middleware;
using CarPool.Api.Options;
using CarPool.Api.Seed;
using CarPool.Api.SignalR;
using CarPool.Api.Filters;
using CarPool.Api.Validators;
using FluentValidation;
using FluentValidation.AspNetCore;
using IdGen.DependencyInjection;
using Infrastructure.BaseDbContexts;
using Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using InquiryAPI.Middleware;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Serilog;
using Vonage.Extensions;
using Vonage.Request;

namespace CarPool
{
    public class Program
    {
        static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Registering services
            builder.Services.AddControllers(options =>
                {
                    // Add global ModelState validation filter
                    options.Filters.Add<ModelStateValidationFilter>();
                })
                .AddJsonOptions(options =>
                {
                    // Configure enums to serialize as strings for output but accept both string and numeric input
                    options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
                });

            // Configure FluentValidation to populate ModelState without auto-validation
            builder.Services.AddFluentValidationAutoValidation(config => 
            {
                config.DisableDataAnnotationsValidation = true;
            });
            builder.Services.AddValidatorsFromAssemblyContaining<TripSaveDtoValidator>();
            
            // Configure AutoMapper
            builder.Services.AddAutoMapper(typeof(Program), typeof(Carpool.Application.Services.UserService), typeof(Carpool.Infrastructure.Repositories.MessageRepository));
            
            // Configure model validation behavior to not return automatic validation responses
            builder.Services.Configure<ApiBehaviorOptions>(options =>
            {
                options.SuppressModelStateInvalidFilter = true;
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
            builder.Services.Configure<Carpool.Infrastructure.Options.AppleAuthOptions>(builder.Configuration.GetSection("AppleAuth"));
            builder.Services.Configure<FirebaseOptions>(builder.Configuration.GetSection("Firebase"));
            builder.Services.Configure<Carpool.Infrastructure.Options.ImgBBOptions>(builder.Configuration.GetSection("ImgBB"));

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

            // Firebase configuration
            try
            {
                var firebaseOptions = builder.Configuration.GetSection("Firebase").Get<FirebaseOptions>();
                if (firebaseOptions != null && !string.IsNullOrEmpty(firebaseOptions.ServiceAccountKeyPath))
                {
                    if (File.Exists(firebaseOptions.ServiceAccountKeyPath))
                    {
                        try
                        {
                            var credential = Google.Apis.Auth.OAuth2.GoogleCredential.FromFile(firebaseOptions.ServiceAccountKeyPath);
                            
                            // Read project ID from the service account JSON file
                            var jsonContent = File.ReadAllText(firebaseOptions.ServiceAccountKeyPath);
                            var serviceAccount = System.Text.Json.JsonSerializer.Deserialize<Dictionary<string, object>>(jsonContent);
                            var projectId = serviceAccount?["project_id"]?.ToString();

                            FirebaseAdmin.FirebaseApp.Create(new FirebaseAdmin.AppOptions()
                            {
                                Credential = credential,
                                ProjectId = projectId
                            });
                            Console.WriteLine($"Firebase initialized successfully for project: {projectId}");
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"Failed to initialize Firebase: {ex.Message}");
                            Console.WriteLine("Push notifications will not work. Check your service account key file.");
                        }
                    }
                    else
                    {
                        Console.WriteLine($"Firebase service account file not found at: {firebaseOptions.ServiceAccountKeyPath}");
                        Console.WriteLine("Push notifications will not work. Please create and configure the service account key file.");
                    }
                }
                else
                {
                    Console.WriteLine("Firebase configuration not found. Push notifications will not work.");
                    Console.WriteLine("To enable push notifications:");
                    Console.WriteLine("1. Create a service account at: https://console.firebase.google.com/");
                    Console.WriteLine("2. Download the JSON key file");
                    Console.WriteLine("3. Update appsettings.json with the file path");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Unexpected error during Firebase configuration: {ex.Message}");
                Console.WriteLine("Push notifications will not work.");
            }

            Console.WriteLine("→ Configuring DbContext...");
            // Configure the DbContext
            builder.Services.AddDbContext<CarPoolDbContext>(options =>
            {
                // Use InMemory database for testing environment
                if (builder.Environment.IsEnvironment("Testing") ||
                    builder.Configuration.GetValue<bool>("UseInMemoryDatabase"))
                {
                    options.UseInMemoryDatabase($"TestDatabase_{Guid.NewGuid()}")
                           .EnableSensitiveDataLogging()
                           .EnableDetailedErrors();
                    Console.WriteLine("  Using InMemory database");
                }
                else
                {
                    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection"));
                    options.UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking);
                    Console.WriteLine("  Using PostgreSQL database");
                }
            });
            Console.WriteLine("✓ DbContext configured");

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

            // Register application services using extension methods
            builder.Services.AddSingleton<IWebCache, WebCache>();
            builder.Services.AddSingleton<IUserIdProvider, SignalRUserIdProvider>();
            builder.Services.AddSingleton<ConversationParticipantCache>();
            builder.Services.AddScoped<IBigIntIdGenerator, BigIntIdGenerator>();
            builder.Services.AddScoped<ConversationParticipantCacheLoadHandler>();
            
            builder.Services.AddRepositories();
            builder.Services.AddServices();
            builder.Services.AddExternalServices(builder.Configuration);

            // Configure trip archival options
            builder.Services.Configure<TripArchivalOptions>(
                builder.Configuration.GetSection(TripArchivalOptions.SectionName));

            // Configure Kafka options
            builder.Services.Configure<KafkaOptions>(
                builder.Configuration.GetSection("Kafka"));

            Console.WriteLine("→ Registering background services...");
            // Register background services
            builder.Services.AddBackgroundServices(builder.Configuration);
            Console.WriteLine("✓ Background services registered");

            Console.WriteLine("→ Configuring SignalR...");
            builder.Services.AddSignalR()
                .AddJsonProtocol(options =>
                {
                    // Configure enums to serialize as strings in SignalR messages
                    options.PayloadSerializerOptions.Converters.Add(new JsonStringEnumConverter());
                });
            Console.WriteLine("✓ SignalR configured");

            Console.WriteLine("→ Building application...");
            var app = builder.Build();
            Console.WriteLine("✓ Application built successfully");

            Console.WriteLine("→ Configuring middleware...");
            // Development environment setup
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
                Console.WriteLine("  Swagger enabled");
            }

            // Enabling HTTPS Redirection
            app.UseHttpsRedirection();

            // Enable static files for photo serving
            app.UseStaticFiles();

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
            if (!app.Environment.IsDevelopment())
            {
                app.UseMiddleware<GlobalExceptionMiddleware>();
            }

            // Health Checks
            app.UseHealthChecks("/health");
            Console.WriteLine("✓ Middleware configured");

            // Apply migrations and seed data on startup (skip for testing)
            if (!app.Environment.IsEnvironment("Testing"))
            {
                Console.WriteLine("→ Applying database migrations...");
                using (var scope = app.Services.CreateScope())
                {
                    var dbContext = scope.ServiceProvider.GetRequiredService<CarPoolDbContext>();
                    dbContext.Database.Migrate();
                    Console.WriteLine("✓ Migrations applied");

                    // Seed initial data
                    Console.WriteLine("→ Seeding database...");
                    var seeder = new DatabaseSeeder(dbContext);
                    await seeder.SeedDataAsync();
                    Console.WriteLine("✓ Database seeded");

                    Console.WriteLine("→ Resetting cache...");
                    var webCache = scope.ServiceProvider.GetRequiredService<IWebCache>();
                    await webCache.Reset();
                    Console.WriteLine("✓ Cache reset");
                }
            }
            else
            {
                Console.WriteLine("  Skipping migrations (Testing environment)");
            }

            // Run the application
            Console.WriteLine("→ Starting application server...");
            app.Run();
            Console.WriteLine("✓ Application stopped");
        }
    }
}
