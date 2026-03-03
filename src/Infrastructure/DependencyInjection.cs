using App.Common.Interfaces;
using App.Common.Models;
using App.Common.Repositories;
using App.Core.Extensions;
using DinkToPdf;
using DinkToPdf.Contracts;
using Infrastructure.DbDriver;
using Infrastructure.Extensions;
using Infrastructure.Repositories;
using Infrastructure.Services.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System.IO;
using System.Reflection;

namespace Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            // reading configuration
            var jwtOptions = configuration
                .GetSection("JwtOptions")
                .Get<JwtOptions>();

            // reading configuration
            var cryptoOptions = configuration
                .GetSection("CryptoOptions")
                .Get<CryptoOptions>();

            services.AddSingleton(jwtOptions);
            services.AddSingleton(cryptoOptions);
            services.AddSingleton<ITokenManager, TokenManager>();
            services.AddSingleton<ICryptoManager, CryptoManager>();
            services.AddSingleton<ISaltService, SaltService>();
            services.AddSingleton<ISecurityHashService, SecurityHashService>();
            services.AddSingleton<IWebRootPathProvider, WebRootPathProvider>();

            // string filePath = $@"{Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location)}\Models\v0.12.4\64 bit\libwkhtmltox.dll";
            string filePath = Path.Combine(Directory.GetCurrentDirectory(), "Models", "v0.12.4", "64 bit", "libwkhtmltox.dll");

            CustomAssemblyLoadContext context = new CustomAssemblyLoadContext();
            context.LoadUnmanagedLibrary(filePath);
            services.AddSingleton(typeof(IConverter), new SynchronizedConverter(new PdfTools()));

            services.AddMapster();

            services.AddScoped<ICurrentUserService, CurrentUserService>();
            services.AddScoped<IConnectionStringFactory, ConnectionStringFactory>();
            services.AddScoped<IOrganizatinService, OrganizatinService>();
            services.AddScoped<IDapperContext, DapperContext>();
            services.AddScoped<ISitePreferenceService, SitePreferenceService>();
            services.AddScoped<IEmailService, EmailService>();


            services.AddDbContext<AppMasterDbContext>
            (
                (provider, options) =>
                {
                    var masterConnectionString = provider
                        .GetService<IConnectionStringFactory>()
                        .GetMasterConnectionString();

                    options.UseSqlServer
                    (
                      masterConnectionString,
                      b => b.MigrationsAssembly(typeof(AppMasterDbContext).Assembly.FullName)
                    );
                }
            );

            services.AddScoped<IAppMasterDbContext>(provider => provider.GetService<AppMasterDbContext>());
            services.AddScoped(typeof(IMasterRepository<>), typeof(EfMasterRepository<>));

            services.AddDbContext<AppOrganizationDbContext>
            (
                (provider, options) =>
                {
                    var organizationConnectionString = provider
                        .GetService<IConnectionStringFactory>()
                        .GetOrganizationConnectionString();

                    options.UseSqlServer
                    (
                      organizationConnectionString,
                      b => b.MigrationsAssembly(typeof(AppOrganizationDbContext).Assembly.FullName)
                    );
                }
            );

            services.AddScoped<IAppOrganizationDbContext>(provider => provider.GetService<AppOrganizationDbContext>());
            services.AddScoped(typeof(IOrganizationRepository<>), typeof(EfOrganizationRepository<>));

            services.RegisterApplicationServices(Assembly.GetExecutingAssembly());
            services.AddHttpClient();

            services.AddJWTAuthentication(jwtOptions);

            return services;
        }
    }
}
