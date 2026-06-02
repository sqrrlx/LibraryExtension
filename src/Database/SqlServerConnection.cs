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
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;

namespace LibraryExtension.Database
{
    /// <summary>
    /// SQL Server database connection manager with async support.
    /// </summary>
    public class SqlServerConnection : IDisposable
    {
        private readonly SqlServerConfig _config;
        private readonly ILogger<SqlServerConnection>? _logger;
        private SqlConnection? _connection;
        private SqlTransaction? _transaction;

        public SqlServerConnection(SqlServerConfig config, ILogger<SqlServerConnection>? logger = null)
        {
            _config = config ?? throw new ArgumentNullException(nameof(config));
            _logger = logger;
        }

        /// <summary>
        /// Gets or creates the SQL connection.
        /// </summary>
        private async Task<SqlConnection> GetConnectionAsync()
        {
            if (_connection == null)
            {
                _connection = new SqlConnection(_config.ConnectionString);
                await _connection.OpenAsync();
                _logger?.LogInformation("SQL Server connection opened");
            }

            return _connection;
        }

        /// <summary>
        /// Executes a query and returns a DataTable.
        /// </summary>
        public async Task<DataTable> ExecuteQueryAsync(string sql, Dictionary<string, object?>? parameters = null)
        {
            try
            {
                var connection = await GetConnectionAsync();
                using (var command = new SqlCommand(sql, connection, _transaction))
                {
                    command.CommandTimeout = _config.CommandTimeout;

                    if (parameters != null)
                    {
                        foreach (var param in parameters)
                        {
                            command.Parameters.AddWithValue(param.Key, param.Value ?? DBNull.Value);
                        }
                    }

                    using (var adapter = new SqlDataAdapter(command))
                    {
                        var dataTable = new DataTable();
                        await Task.Run(() => adapter.Fill(dataTable));
                        _logger?.LogDebug($"Query executed successfully. Rows: {dataTable.Rows.Count}");
                        return dataTable;
                    }
                }
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "Error executing query");
                throw;
            }
        }

        /// <summary>
        /// Executes a non-query command (INSERT, UPDATE, DELETE).
        /// </summary>
        public async Task<int> ExecuteNonQueryAsync(string sql, Dictionary<string, object?>? parameters = null)
        {
            try
            {
                var connection = await GetConnectionAsync();
                using (var command = new SqlCommand(sql, connection, _transaction))
                {
                    command.CommandTimeout = _config.CommandTimeout;

                    if (parameters != null)
                    {
                        foreach (var param in parameters)
                        {
                            command.Parameters.AddWithValue(param.Key, param.Value ?? DBNull.Value);
                        }
                    }

                    var rowsAffected = await command.ExecuteNonQueryAsync();
                    _logger?.LogDebug($"Non-query executed. Rows affected: {rowsAffected}");
                    return rowsAffected;
                }
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "Error executing non-query");
                throw;
            }
        }

        /// <summary>
        /// Executes a scalar query (returns single value).
        /// </summary>
        public async Task<object?> ExecuteScalarAsync(string sql, Dictionary<string, object?>? parameters = null)
        {
            try
            {
                var connection = await GetConnectionAsync();
                using (var command = new SqlCommand(sql, connection, _transaction))
                {
                    command.CommandTimeout = _config.CommandTimeout;

                    if (parameters != null)
                    {
                        foreach (var param in parameters)
                        {
                            command.Parameters.AddWithValue(param.Key, param.Value ?? DBNull.Value);
                        }
                    }

                    var result = await command.ExecuteScalarAsync();
                    _logger?.LogDebug("Scalar query executed");
                    return result;
                }
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "Error executing scalar query");
                throw;
            }
        }

        /// <summary>
        /// Begins a new transaction.
        /// </summary>
        public async Task BeginTransactionAsync()
        {
            var connection = await GetConnectionAsync();
            _transaction = (SqlTransaction)await connection.BeginTransactionAsync();
            _logger?.LogInformation("Transaction started");
        }

        /// <summary>
        /// Commits the current transaction.
        /// </summary>
        public async Task CommitAsync()
        {
            if (_transaction != null)
            {
                await _transaction.CommitAsync();
                _transaction.Dispose();
                _transaction = null;
                _logger?.LogInformation("Transaction committed");
            }
        }

        /// <summary>
        /// Rolls back the current transaction.
        /// </summary>
        public async Task RollbackAsync()
        {
            if (_transaction != null)
            {
                await _transaction.RollbackAsync();
                _transaction.Dispose();
                _transaction = null;
                _logger?.LogInformation("Transaction rolled back");
            }
        }

        public void Dispose()
        {
            _transaction?.Dispose();
            _connection?.Dispose();
            _logger?.LogInformation("SQL Server connection closed");
        }
    }
}
