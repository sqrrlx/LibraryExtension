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

namespace LibraryExtension.Database
{
    /// <summary>
    /// Configuration for SQL Server connection.
    /// </summary>
    public class SqlServerConfig
    {
        /// <summary>
        /// Gets or sets the SQL Server connection string.
        /// </summary>
        public string ConnectionString { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the command timeout in seconds (default: 30).
        /// </summary>
        public int CommandTimeout { get; set; } = 30;

        /// <summary>
        /// Gets or sets the maximum connection pool size (default: 100).
        /// </summary>
        public int MaxPoolSize { get; set; } = 100;

        /// <summary>
        /// Gets or sets the minimum connection pool size (default: 5).
        /// </summary>
        public int MinPoolSize { get; set; } = 5;

        /// <summary>
        /// Gets or sets whether connection pooling is enabled (default: true).
        /// </summary>
        public bool EnablePooling { get; set; } = true;
    }
}
