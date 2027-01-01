using GYM.Application.Abstractions.Caching;
using GYM.Application.Abstractions.Hashing;
using GYM.Application.ServicesInterfaces;
using GYM.Domain.Abstractions;
using GYM.Domain.Repositories;
using GYM.Infrastructure.Abstractions;
using GYM.Infrastructure.Extensions;
using GYM.Infrastructure.Repositories;
using GYM.Infrastructure.Services.Auth;
using GYM.Infrastructure.Services.Caching;
using GYM.Infrastructure.Services.Email;
using GYM.Infrastructure.Services.Hashing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using StackExchange.Redis;

namespace GYM.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        // =========== Repositories ===========
        services.AddScoped<IPersonRepository, PersonRepository>();
        services.AddScoped<IRoleRepository, RoleRepository>();
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IGymRepository, GymRepository>();
        services.AddScoped<IExerciseRepository, ExerciseRepository>();
        services.AddScoped<ITrainerRepository, TrainerRepository>();
        services.AddScoped<IMemberRepository, MemberRepository>();
        services.AddScoped<IAttendanceRepository, AttendanceRepository>();
        services.AddScoped<IMembershipPlanRepository, MembershipPlanRepository>();
        services.AddScoped<ISubscriptionRepository, SubscriptionRepository>();
        services.AddScoped<IPaymentRepository, PaymentRepository>();
        services.AddScoped<IWorkoutPlanRepository, WorkoutPlanRepository>();
        services.AddScoped<IWorkoutPlanExerciseRepository, WorkoutPlanExerciseRepository>();
        services.AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();

        // =========== Services ===========
        services.AddScoped<ITokenService, TokenService>();
        services.AddScoped<IRefreshTokenHasher, Sha256RefreshTokenHasher>();
        services.AddScoped<IEmailVerificationTokenHasher, Sha256RefreshTokenHasher>();
        services.AddScoped<IPasswordHasher, BCryptHasher>();
        services.AddOptions<ResendEmailOptions>()
            .Bind(configuration.GetSection(ResendEmailOptions.SectionName))
            .PostConfigure(options =>
            {
                if (string.IsNullOrWhiteSpace(options.ApiKey))
                {
                    options.ApiKey =
                        configuration["RESEND_API_KEY"] ?? string.Empty;
                }
            })
            .Validate(
                options => options.GetValidationError() is null,
                "Resend email settings are missing or invalid.")
            .ValidateOnStart();
        services.AddOptions<GoogleOAuthOptions>()
            .Bind(configuration.GetSection(GoogleOAuthOptions.SectionName));
        services.AddHttpClient<IGoogleOAuthClient, GoogleOAuthClient>((sp, client) =>
        {
            var googleOptions = sp.GetRequiredService<IOptions<GoogleOAuthOptions>>().Value;
            client.Timeout = TimeSpan.FromSeconds(googleOptions.TimeoutSeconds);
        });

        services.AddHttpClient<IEmailService, ResendEmailService>((sp, client) =>
        {
            var emailOptions = sp.GetRequiredService<IOptions<ResendEmailOptions>>().Value;
            var baseUrl = emailOptions.BaseUrl.EndsWith('/')
                ? emailOptions.BaseUrl
                : $"{emailOptions.BaseUrl}/";
            client.BaseAddress = new Uri(baseUrl);
            client.Timeout = TimeSpan.FromSeconds(emailOptions.TimeoutSeconds);
        });

        // =========== Redis ===========

        var redisOptions = ConnectionStringNormalizer.ParseRedisConfiguration(
            configuration.GetConnectionString("Redis"));

        services.AddHybridCache();
        services.AddStackExchangeRedisCache(options =>
        {
            options.ConfigurationOptions = redisOptions;

            options.InstanceName = "GYM:";
        });

        services.AddSingleton<IConnectionMultiplexer>(_ =>
            ConnectionMultiplexer.Connect(redisOptions));

        services.AddScoped<ICacheService, CacheService>();
        services.AddSingleton<IRedisService, RedisService>();
        services.AddSingleton<IPendingRegistrationStore, RedisPendingRegistrationStore>();

        return services;
    }
}