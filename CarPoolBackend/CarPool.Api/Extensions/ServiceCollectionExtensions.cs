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
using CarPool.Api.Options;
using CarPool.Api.SignalR;
using Confluent.Kafka;
using Infrastructure.BaseDbContexts;
using Infrastructure.Repositories;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Options;

namespace CarPool.Api.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddRepositories(this IServiceCollection services)
        {
            services.AddScoped<IUnitOfWork, UnitOfWork>();
            services.AddScoped<ILocationRepository, LocationRepository>();
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<IUserReviewRepository, UserReviewRepository>();
            services.AddScoped<ICarRepository, CarRepository>();
            services.AddScoped<IMessageRepository, MessageRepository>();
            services.AddScoped<IConversationRepository, ConversationRepository>();
            
            // Active trip repositories
            services.AddScoped<IActiveTripRepository, ActiveTripRepository>();
            services.AddScoped<IActiveTripReservationRepository, ActiveTripReservationRepository>();
            
            // Trip archival repositories
            services.AddScoped<ITripArchivalRepository, TripArchivalRepository>();
            
            // Archived trip repositories
            services.AddScoped<IArchivedTripRepository, ArchivedTripRepository>();

            return services;
        }

        public static IServiceCollection AddServices(this IServiceCollection services)
        {
            services.AddScoped<ILocationService, LocationService>();
            services.AddScoped<IUserService, UserService>();
            // Configure photo storage - now only supports ImgBB
            services.AddSingleton<IPhotoStorageService, ImgBBPhotoStorageService>();
            services.AddScoped<IUserReviewService, UserReviewService>();
            services.AddScoped<IUserTokenService, UserTokenService>();
            services.AddScoped<ITripService, TripService>();
            services.AddScoped<ITripReservationService, TripReservationService>();
            services.AddScoped<ICarService, CarService>();
            services.AddScoped<IMessageService, MessageService>();
            services.AddScoped<IConversationService, ConversationService>();
            services.AddScoped<IUserAuthCacheService, UserAuthCacheService>();
            services.AddScoped<IProfilePictureService, ProfilePictureService>();
            
            // Trip archival services
            services.AddScoped<ITripArchivalService, TripArchivalService>();
            
            // Archived trip services
            services.AddScoped<IArchivedTripService, ArchivedTripService>();
            
            // Firebase notification service
            services.AddScoped<IFirebaseNotificationService, FirebaseNotificationService>();
            
            // Photo URL transformation service
            services.AddScoped<IPhotoUrlService, PhotoUrlService>();
            
            // Failed message handling
            services.AddScoped<IFailedMessageHandler, FailedMessageHandler>();
            
            // Message processing
            services.AddScoped<IMessageDeserializer, MessageDeserializer>();

            return services;
        }

        public static IServiceCollection AddExternalServices(this IServiceCollection services, IConfiguration configuration)
        {
            // Authentication services
            services.AddScoped<IUserVerifier, VonageUserVerifier>();
#if DEBUG
            services.AddScoped<IPhoneAuthService, PhoneOtpServiceDevelopment>();
#else
            services.AddScoped<IPhoneAuthService, PhoneOtpServiceProduction>();
#endif
            services.AddScoped<IFacebookGraphApiService, FacebookGraphApiService>();
            services.AddScoped<IFacebookUserService, FacebookUserService>();
            services.AddScoped<IFacebookAuthService, FacebookTokenValidator>();
            services.AddScoped<IAppleAuthService, AppleTokenValidator>();

            // External event producer (Kafka)
            var kafkaOptions = configuration.GetSection("Kafka").Get<KafkaOptions>()!;
            var config = new ProducerConfig { BootstrapServers = kafkaOptions.BootstrapServers };

            services.AddScoped<IExternalEventProducer<Message>>(provider =>
            {
                var logger = provider.GetRequiredService<ILogger<KafkaEventProducer<Message>>>();
                return new KafkaEventProducer<Message>(config, logger);
            });

            // Add string-based producer for DLQ messages
            services.AddScoped<IExternalEventProducer<string>>(provider =>
            {
                var logger = provider.GetRequiredService<ILogger<KafkaEventProducer<string>>>();
                return new KafkaEventProducer<string>(config, logger);
            });

            return services;
        }

        public static IServiceCollection AddBackgroundServices(this IServiceCollection services, IConfiguration configuration)
        {
            // Register message processing services
            RegisterMessageProcessingServices(services, configuration);
            
            // Core background services
            services.AddHostedService<CacheLoader>();
            services.AddHostedService<MessageInserter>();
            services.AddHostedService<MessageNotificationSender>();
            
            // Add trip archival hosted service only if enabled
            var tripArchivalConfig = configuration.GetSection(TripArchivalOptions.SectionName);
            if (tripArchivalConfig.GetValue<bool>("Enabled", true))
            {
                services.AddSingleton<TripArchivalHostedService>();
                services.AddHostedService(provider => provider.GetRequiredService<TripArchivalHostedService>());
            }

            return services;
        }

        private static void RegisterMessageProcessingServices(IServiceCollection services, IConfiguration configuration)
        {
            // Kafka configuration
            var kafkaOptions = configuration.GetSection("Kafka").Get<KafkaOptions>()!;
            var consumerConfig = new ConsumerConfig
            {
                GroupId = "messageInserter",
                AutoOffsetReset = AutoOffsetReset.Earliest,
                EnableAutoCommit = false,
                BootstrapServers = kafkaOptions.BootstrapServers
            };

            // Register message processing services  
            services.AddSingleton<IMessageConsumer<string>>(provider =>
            {
                var logger = provider.GetRequiredService<ILogger<KafkaMessageConsumer<string, string>>>();
                return new KafkaMessageConsumer<string, string>(consumerConfig, logger);
            });

            services.AddScoped<IMessageProcessor, MessageProcessor>();
        }

    }
}