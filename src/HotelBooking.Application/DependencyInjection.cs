using Microsoft.Extensions.DependencyInjection;
using System.Reflection;
using FluentValidation;

namespace HotelBooking.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddAutoMapper(cfg => cfg.AddMaps(Assembly.GetExecutingAssembly()));
        services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());

        // Register Services
        services.AddScoped<Interfaces.Services.IAuthService, Services.AuthService>();
        services.AddScoped<Interfaces.Services.IHotelService, Services.HotelService>();
        services.AddScoped<Interfaces.Services.IBookingService, Services.BookingService>();
        services.AddScoped<Interfaces.Services.ISearchService, Services.SearchService>();

        return services;
    }
}
