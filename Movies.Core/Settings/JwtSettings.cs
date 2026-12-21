namespace Movies.Core.Settings
{
    /// <summary>
    /// Settings for creating and validating JWTs. Bound from the "JwtSettings" configuration section.
    /// </summary>
    public class JwtSettings
    {
        /// <summary>
        /// The signing key. At least 32 characters. Stored in User Secrets, never in appsettings.json.
        /// </summary>
        public string Secret { get; set; } = string.Empty;

        /// <summary>
        /// Who issues the token (this API).
        /// </summary>
        public string Issuer { get; set; } = string.Empty;

        /// <summary>
        /// Who the token is for (the clients of this API).
        /// </summary>
        public string Audience { get; set; } = string.Empty;

        /// <summary>
        /// How long a token is valid. Short-lived tokens limit the damage if one leaks.
        /// </summary>
        public int ExpiresInMinutes { get; set; } = 15;
    }
}
