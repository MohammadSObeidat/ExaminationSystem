using ExaminationSystem.Common;
using FluentValidation;

namespace ExaminationSystem.Features
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddFeature(
            this IServiceCollection services)
        {
            var assembly = typeof(DependencyInjection).Assembly;

            // MediatR
            services.AddMediatR(cfg =>
            {
                cfg.RegisterServicesFromAssembly(assembly);

                cfg.AddOpenBehavior(typeof(ValidationBehavior<,>));
            });

            // AutoMapper
            services.AddAutoMapper(assembly);

            // FluentValidation
            services.AddValidatorsFromAssembly(assembly);

            return services;
        }
    }
}
