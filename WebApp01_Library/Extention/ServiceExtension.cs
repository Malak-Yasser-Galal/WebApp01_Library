using WebApp01_Library.Repository;
using WebApp01_Library.Service;

namespace WebApp01_Library.Extention
{
    public static class ServiceExtension
    {
        public static void AddAppServices(this IServiceCollection services)
        {
            // Repositories
            services.AddScoped<AuthorRepository>();
            services.AddScoped<BookRepository>();
            services.AddScoped<BorrowerRepository>();

            // Services
            services.AddScoped<AuthorService>();
            services.AddScoped<BookService>();
            services.AddScoped<BorrowerService>();
            services.AddScoped<LoanService>();
        }
    }
}
