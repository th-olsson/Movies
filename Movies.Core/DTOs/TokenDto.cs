namespace Movies.Core.DTOs
{
    /// <summary>
    /// A JWT to send in the Authorization header as "Bearer {token}".
    /// </summary>
    public record TokenDto
    {
        /// <summary>
        /// The signed JWT.
        /// </summary>
        public required string Token { get; init; }

        /// <summary>
        /// When the token expires (UTC).
        /// </summary>
        public required DateTime ExpiresAt { get; init; }
    }
}
