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
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using StackExchange.Redis;

namespace LibraryExtension.Caching
{
    /// <summary>
    /// Redis distributed cache implementation.
    /// </summary>
    public class RedisCache : IDisposable
    {
        private readonly RedisConfig _config;
        private readonly ILogger<RedisCache>? _logger;
        private IConnectionMultiplexer? _connection;
        private IDatabase? _database;

        public RedisCache(RedisConfig config, ILogger<RedisCache>? logger = null)
        {
            _config = config ?? throw new ArgumentNullException(nameof(config));
            _logger = logger;
        }

        /// <summary>
        /// Gets or creates the Redis connection.
        /// </summary>
        private async Task<IDatabase> GetDatabaseAsync()
        {
            if (_database == null)
            {
                var options = ConfigurationOptions.Parse($"{_config.Host}:{_config.Port}");
                options.AllowAdmin = _config.AllowAdmin;
                options.ConnectTimeout = _config.ConnectTimeout;
                options.DefaultDatabase = _config.Database;

                _connection = await ConnectionMultiplexer.ConnectAsync(options);
                _database = _connection.GetDatabase(_config.Database);
                _logger?.LogInformation($"Redis connection established at {_config.Host}:{_config.Port}");
            }

            return _database;
        }

        /// <summary>
        /// Retrieves a value from cache.
        /// </summary>
        public async Task<T?> GetAsync<T>(string key)
        {
            try
            {
                var db = await GetDatabaseAsync();
                var value = await db.StringGetAsync(key);

                if (value.IsNullOrEmpty)
                {
                    _logger?.LogDebug($"Cache miss for key: {key}");
                    return default;
                }

                var result = JsonSerializer.Deserialize<T>(value.ToString());
                _logger?.LogDebug($"Cache hit for key: {key}");
                return result;
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, $"Error retrieving key from cache: {key}");
                throw;
            }
        }

        /// <summary>
        /// Retrieves a string value from cache.
        /// </summary>
        public async Task<string?> GetStringAsync(string key)
        {
            try
            {
                var db = await GetDatabaseAsync();
                var value = await db.StringGetAsync(key);
                return value.IsNullOrEmpty ? null : value.ToString();
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, $"Error retrieving string key from cache: {key}");
                throw;
            }
        }

        /// <summary>
        /// Sets a value in cache with expiration.
        /// </summary>
        public async Task SetAsync<T>(string key, T value, TimeSpan? expiry = null)
        {
            try
            {
                var db = await GetDatabaseAsync();
                var json = JsonSerializer.Serialize(value);
                await db.StringSetAsync(key, json, expiry);
                _logger?.LogDebug($"Value cached for key: {key}, Expiry: {expiry?.TotalSeconds} seconds");
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, $"Error caching value for key: {key}");
                throw;
            }
        }

        /// <summary>
        /// Sets a string value in cache with expiration.
        /// </summary>
        public async Task SetStringAsync(string key, string value, TimeSpan? expiry = null)
        {
            try
            {
                var db = await GetDatabaseAsync();
                await db.StringSetAsync(key, value, expiry);
                _logger?.LogDebug($"String cached for key: {key}");
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, $"Error caching string for key: {key}");
                throw;
            }
        }

        /// <summary>
        /// Removes a key from cache.
        /// </summary>
        public async Task<bool> RemoveAsync(string key)
        {
            try
            {
                var db = await GetDatabaseAsync();
                var removed = await db.KeyDeleteAsync(key);
                _logger?.LogDebug($"Cache key removed: {key}, Result: {removed}");
                return removed;
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, $"Error removing cache key: {key}");
                throw;
            }
        }

        /// <summary>
        /// Checks if a key exists in cache.
        /// </summary>
        public async Task<bool> ExistsAsync(string key)
        {
            try
            {
                var db = await GetDatabaseAsync();
                return await db.KeyExistsAsync(key);
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, $"Error checking cache key existence: {key}");
                throw;
            }
        }

        /// <summary>
        /// Gets time to live for a key.
        /// </summary>
        public async Task<TimeSpan?> GetTimeToLiveAsync(string key)
        {
            try
            {
                var db = await GetDatabaseAsync();
                return await db.KeyTimeToLiveAsync(key);
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, $"Error getting TTL for key: {key}");
                throw;
            }
        }

        /// <summary>
        /// Flushes all keys from the current database.
        /// </summary>
        public async Task FlushAsync()
        {
            try
            {
                var db = await GetDatabaseAsync();
                var server = _connection?.GetServer(_connection.GetEndPoints()[0]);
                if (server != null)
                {
                    await server.FlushDatabaseAsync(_config.Database);
                    _logger?.LogInformation($"Cache flushed for database: {_config.Database}");
                }
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "Error flushing cache");
                throw;
            }
        }

        public void Dispose()
        {
            _connection?.Dispose();
            _logger?.LogInformation("Redis connection closed");
        }
    }
}
