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

namespace LibraryExtension.Caching
{
    /// <summary>
    /// Configuration for Redis connection.
    /// </summary>
    public class RedisConfig
    {
        /// <summary>
        /// Gets or sets the Redis host (default: localhost).
        /// </summary>
        public string Host { get; set; } = "localhost";

        /// <summary>
        /// Gets or sets the Redis port (default: 6379).
        /// </summary>
        public int Port { get; set; } = 6379;

        /// <summary>
        /// Gets or sets the Redis database number (default: 0).
        /// </summary>
        public int Database { get; set; } = 0;

        /// <summary>
        /// Gets or sets the password for Redis authentication.
        /// </summary>
        public string? Password { get; set; }

        /// <summary>
        /// Gets or sets the connection timeout in milliseconds (default: 5000).
        /// </summary>
        public int ConnectTimeout { get; set; } = 5000;

        /// <summary>
        /// Gets or sets whether admin commands are allowed (default: false).
        /// </summary>
        public bool AllowAdmin { get; set; } = false;

        /// <summary>
        /// Gets or sets whether SSL is enabled (default: false).
        /// </summary>
        public bool Ssl { get; set; } = false;
    }
}
