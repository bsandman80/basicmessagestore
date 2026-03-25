using System;
using Microsoft.Extensions.Configuration;

namespace BasicMessageStore.Configuration
{
    /// <summary>
    /// Simple configuration provider which provides settings stored in a appsettings file.
    /// Environment variables take precedence over appsettings values for sensitive configuration.
    /// </summary>
    public class AppSettingConfigurationProvider : IConfigurationProvider
    {
        private readonly IConfiguration _configuration;
        private const int DefaultTokenExpirationMinutes = 20;

        public AppSettingConfigurationProvider(IConfiguration configuration)
        {
            _configuration = configuration;

        }

        public string ConnectionString => _configuration["Database:ConnectionString"];

        /// <summary>
        /// The JWT secret key. Checks the BMS_SECRET_KEY environment variable first,
        /// falling back to the appsettings value if not set.
        /// </summary>
        public string TokenSecret =>
            Environment.GetEnvironmentVariable("BMS_SECRET_KEY")
            ?? _configuration["Security:SecretKey"];

        public string TokenIssuer => _configuration["Security:Issuer"];
        public string TokenAudience => _configuration["Security:Audience"];

        public int TokenExpirationMinutes => !int.TryParse(_configuration["Security:TokenExpirationMinutes"], out var ret) ? DefaultTokenExpirationMinutes : ret;
    }
}