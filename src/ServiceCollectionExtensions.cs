// Licensed under the Apache License, Version 2.0 (the "License");
// you may not use this file except in compliance with the License.
// You may obtain a copy of the License at
//
//     http://www.apache.org/licenses/LICENSE-2.0
//
// Unless required by applicable law or agreed to in writing, software
// distributed under the License is distributed on an "AS IS" BASIS,
// WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
// See the License for the specific language governing permissions and
// limitations under the License.

using System;
using LibraryExtension.Caching;
using LibraryExtension.Database;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace LibraryExtension
{
    /// <summary>
    /// Extension methods for registering LibraryExtension services.
    /// </summary>
    public static class ServiceCollectionExtensions
    {
        /// <summary>
        /// Adds SQL Server connection service to the service collection.
        /// </summary>
        public static IServiceCollection AddSqlServerConnection(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            var config = configuration.GetSection("Database:SqlServer").Get<SqlServerConfig>();
            if (config == null)
            {
                throw new InvalidOperationException("SQL Server configuration not found");
            }

            services.AddSingleton(config);
            services.AddTransient<SqlServerConnection>();
            return services;
        }

        /// <summary>
        /// Adds SQL Server connection service with custom configuration.
        /// </summary>
        public static IServiceCollection AddSqlServerConnection(
            this IServiceCollection services,
            SqlServerConfig config)
        {
            services.AddSingleton(config);
            services.AddTransient<SqlServerConnection>();
            return services;
        }

        /// <summary>
        /// Adds Redis cache service to the service collection.
        /// </summary>
        public static IServiceCollection AddRedisCache(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            var config = configuration.GetSection("Cache:Redis").Get<RedisConfig>();
            if (config == null)
            {
                throw new InvalidOperationException("Redis configuration not found");
            }

            services.AddSingleton(config);
            services.AddSingleton<RedisCache>();
            return services;
        }

        /// <summary>
        /// Adds Redis cache service with custom configuration.
        /// </summary>
        public static IServiceCollection AddRedisCache(
            this IServiceCollection services,
            RedisConfig config)
        {
            services.AddSingleton(config);
            services.AddSingleton<RedisCache>();
            return services;
        }

        /// <summary>
        /// Adds all LibraryExtension services.
        /// </summary>
        public static IServiceCollection AddLibraryExtension(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            services.AddSqlServerConnection(configuration);
            services.AddRedisCache(configuration);
            return services;
        }
    }
}
