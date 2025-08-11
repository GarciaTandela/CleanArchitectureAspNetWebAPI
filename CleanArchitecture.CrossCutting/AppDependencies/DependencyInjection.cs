using CleanArchitecture.Application.Members.Commands.Validations;
using CleanArchitecture.Domain.Abstractions;
using CleanArchitecture.Infrastructure.Context;
using CleanArchitecture.Infrastructure.Repositories;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MySqlConnector;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace CleanArchitecture.CrossCutting.AppDependencies
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            // Register DbContext
            string? mySqlConnectionString = configuration.GetConnectionString("DefaultConnection");

            services.AddDbContext<AppDbContext>(options =>
            {
                options.UseMySql(mySqlConnectionString, ServerVersion.AutoDetect(mySqlConnectionString));
            });

            // Dapper Conection
            services.AddScoped<IDbConnection>(provider =>
            {
                var connection = new MySqlConnection(mySqlConnectionString);
                connection.Open();
                return connection;
            });

            services.AddScoped<IMemberRepository, MemberRepository>();
            services.AddScoped<IMemberDapperRepository, MemberDapperRepository>();
            services.AddScoped<IUnitOfWork, UnitOfWork>();

            Assembly? myHandlers = AppDomain.CurrentDomain.Load("CleanArchitecture.Application");
            services.AddMediatR(cfg =>
            {
                // Registration of handlers and behaviors
                cfg.RegisterServicesFromAssemblies(myHandlers);
                cfg.AddOpenBehavior(typeof(ValidationBehaviour<,>));
            });

            // Register FluentValidation validators
            services.AddValidatorsFromAssembly(Assembly.Load("CleanArchitecture.Application"));

            return services;
        }
    }
}
