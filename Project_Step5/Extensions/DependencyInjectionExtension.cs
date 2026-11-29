using Project_Step5.Interfaces;
using Project_Step5.Services;

namespace Project_Step5.Extensions
{
    public static class DependencyInjectionExtension
    {
        public static IServiceCollection DIExtension(this IServiceCollection Services)
        {
            Services.AddScoped<IUserService, UserService>();
            return Services;
        }
    }
}
