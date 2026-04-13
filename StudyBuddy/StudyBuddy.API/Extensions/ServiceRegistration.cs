using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using StudyBuddy.API.Services;
using StudyBuddy.Application.Behaviors;
using StudyBuddy.Application.Features.AI.Queries.GenerateLesson;
using StudyBuddy.Application.Interfaces;
using StudyBuddy.Application.Mappings;
using StudyBuddy.Infrastructure.Persistence;
using StudyBuddy.Infrastructure.Repositories;

namespace StudyBuddy.API.Extensions
{
    public static class ServiceRegistration
    {
        public static void AddApplicationServices(this IServiceCollection services)
        {
            services.AddMediatR(cfg =>
                cfg.RegisterServicesFromAssembly(typeof(MappingProfile).Assembly));

            services.AddValidatorsFromAssembly(typeof(GenerateLessonValidator).Assembly);
            services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
            services.AddMemoryCache();
            services.AddAutoMapper(cfg => cfg.AddProfile<MappingProfile>());
        }

        public static void AddInfrastructureServices(this IServiceCollection services, IConfiguration config)
        {
            services.AddDbContext<AppDbContext>(options =>
                options.UseSqlServer(config.GetConnectionString("DefaultConnection")));

            services.AddHttpClient<IAIService, AIService>();
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<IQuizRepository, QuizRepository>();
            services.AddScoped<IProgressRepository, ProgressRepository>();
            services.AddScoped<IJwtTokenService, JwtTokenService>();
            services.AddScoped<IEmailService, EmailService>();
        }
    }
}
