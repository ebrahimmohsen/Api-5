using DomainLayer.Contracts;
using E_Commerce.CustomMiddleWares;
using System.Threading.Tasks;

namespace E_Commerce.Extentions
{
    public static class WebApplicationRegistration
    {
        public static async Task SeedDataAsync(this WebApplication app)
        {
            var scope = app.Services.CreateScope();

            var seed = scope.ServiceProvider.GetRequiredService<IDataSeeding>();

            await seed.DataSeedAsync();
        }

        public static IApplicationBuilder UseCustomExceptionMiddleWare(this IApplicationBuilder app)
        {
            app.UseMiddleware<CustomExceptionHandlerMiddleWare>();

            return app;
        }

        public static IApplicationBuilder UseSwaggerMiddleWares(this IApplicationBuilder app)
        {
            app.UseSwagger();
            app.UseSwaggerUI();
            return app;
        
    }
    }
}
