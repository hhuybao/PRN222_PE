using DataAcess.DAOs;
using GroupProjectDataAccess.DAO;
using GroupProjectRepositories.Interfaces;
using GroupProjectServices.Interfaces;
using GroupProjectServices.Services;
using GroupProjectRepositories.Repositories;

namespace Web.Extensions
{
    public static class DependencyInjectionExtensions
    {
        public static IServiceCollection AddCoreInfrastructure(this IServiceCollection services)
        {
            // ==============================
            // DAOs
            // ==============================
            services.AddScoped<UserDAO>();
            services.AddScoped<TeamDAO>();
            services.AddScoped<ProjectDAO>();

            // ==============================
            // Repositories
            // ==============================
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<ITeamRepository, TeamRepository>();
            services.AddScoped<IProjectRepository, ProjectRepository>();

            // ==============================
            // Services
            // ==============================
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<ITeamService, TeamService>();
            services.AddScoped<IProjectService, ProjectService>();

            return services;
        }
    }
}
