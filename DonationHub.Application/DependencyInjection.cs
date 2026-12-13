using DonationHub.Application.Common.Behaviors;
using DonationHub.Application.Features.Authentication;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.DependencyInjection;

using System.Reflection;

namespace DonationHub.Application
{
     public static class DependencyInjection
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            // Register application services here.
            var assembly = Assembly.GetExecutingAssembly();
            services.AddSingleton<TimeProvider>(TimeProvider.System);
            services.AddMediatR(config => config.RegisterServicesFromAssembly(assembly));
            services.AddValidatorsFromAssembly(assembly);
            services.AddScoped<AuthSessionIssuer>();
            services.AddTransient(
                typeof(IPipelineBehavior<,>),
                typeof(ValidationBehavior<,>));
            //register from task 1
            return services;
        }
    }
}
