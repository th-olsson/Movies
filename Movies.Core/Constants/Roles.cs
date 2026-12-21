namespace Movies.Core.Constants
{
    // Role names in one place, used by the seeder, the auth service and [Authorize(Roles = ...)]
    public static class Roles
    {
        public const string Admin = "Admin";
        public const string User = "User";

        public static readonly IReadOnlyList<string> All = [Admin, User];
    }
}