# LibraryExtension

A comprehensive C# database extension library providing seamless integration with SQL Server and Redis caching solutions.

## Overview

LibraryExtension is a robust DLL that extends database connectivity and caching capabilities for .NET applications. It simplifies SQL Server operations and Redis integration, providing a clean API for database access and distributed caching.

## Features

- **SQL Server Support**
  - Connection pooling and management
  - Async/await support
  - Query execution helpers
  - Transaction management
  - Parameter mapping utilities

- **Redis Integration**
  - Distributed caching layer
  - Cache invalidation strategies
  - Serialization support
  - Connection multiplexing
  - High-performance data operations

## Installation

### NuGet Package
```bash
dotnet add package LibraryExtension
```

### From Source
```bash
git clone https://github.com/sqrrlx/LibraryExtension.git
cd LibraryExtension
dotnet build
```

## Quick Start

### SQL Server Connection

```csharp
using LibraryExtension.Database;

// Initialize connection
var sqlConfig = new SqlServerConfig
{
    ConnectionString = "Server=localhost;Database=MyDb;User Id=sa;Password=YourPassword;"
};

var dbConnection = new SqlServerConnection(sqlConfig);

// Execute query
var result = await dbConnection.ExecuteQueryAsync("SELECT * FROM Users");
```

### Redis Caching

```csharp
using LibraryExtension.Caching;

// Initialize Redis cache
var redisConfig = new RedisConfig
{
    Host = "localhost",
    Port = 6379
};

var cache = new RedisCache(redisConfig);

// Set and get cache
await cache.SetAsync("user:123", userObject, TimeSpan.FromHours(1));
var cachedUser = await cache.GetAsync("user:123");
```

## Configuration

### appsettings.json

```json
{
  "Database": {
    "SqlServer": {
      "ConnectionString": "Server=localhost;Database=MyDb;Integrated Security=true;"
    }
  },
  "Cache": {
    "Redis": {
      "Host": "localhost",
      "Port": 6379,
      "Database": 0
    }
  }
}
```

## API Reference

### SqlServerConnection
- `ExecuteQueryAsync(sql)` - Execute SELECT query
- `ExecuteNonQueryAsync(sql, parameters)` - Execute INSERT/UPDATE/DELETE
- `ExecuteScalarAsync(sql, parameters)` - Execute query returning single value
- `BeginTransactionAsync()` - Start transaction

### RedisCache
- `GetAsync(key)` - Retrieve cached value
- `SetAsync(key, value, expiry)` - Cache value with expiration
- `RemoveAsync(key)` - Delete cache entry
- `FlushAsync()` - Clear all cache

## Requirements

- .NET Framework 4.7.2+ or .NET Core 3.1+
- SQL Server 2016 or later
- Redis 5.0 or later (for caching features)

## Contributing

Contributions are welcome! Please follow these steps:

1. Fork the repository
2. Create a feature branch (`git checkout -b feature/amazing-feature`)
3. Commit your changes (`git commit -m 'Add amazing feature'`)
4. Push to the branch (`git push origin feature/amazing-feature`)
5. Open a Pull Request

## License

This project is licensed under the Apache License 2.0 - see the [LICENSE](LICENSE) file for details.

## Support

For issues, questions, or suggestions, please open an [Issue](https://github.com/sqrrlx/LibraryExtension/issues) on GitHub.

## Changelog

### Version 1.0.0
- Initial release
- SQL Server support
- Redis caching integration
