using Microsoft.AspNetCore.Identity;
using ZealandZooLib.model;

//Formålet med TestUserInitializer er at gøre det nemmere for alle gruppemedlemmer at få fungerende loginoplysninger på deres lokale databaser.
//Kaldes Data Seeding eller Data Initialization
//
//static class          Klassen kan anvendes uden at oprette et objekt af den
//CreateScope()	        Giver adgang til vores scoped services
//GetRequiredService()	Henter services fra Dependency Injection
//IConfiguration	    Henter oplysninger fra blandt andet User Secrets
//SingleOrDefault()	    Finder den eksisterende bruger
//HashPassword()	    Genererer et sikkert password hash
//SaveChanges()	        Gemmer ændringerne i MSSQL
//
//Ingen passwords eller passwordhashes skal ligge på GitHub.


namespace ZealanZoo.Data
{
    public static class TestUserInitializer
    {
        public static void Initialize(
            IServiceProvider services,
            IConfiguration configuration)
        {
            // Create a scope for database access
            using var scope = services.CreateScope();

            var context = scope.ServiceProvider
                .GetRequiredService<ZealandProjectsContext>();

            var passwordHasher = scope.ServiceProvider
                .GetRequiredService<IPasswordHasher<User>>();

            string[] roles = { "Staff", "Student" };

            foreach (string role in roles)
            {
                // Retrieve test account configuration
                var email = configuration[$"TestUsers:{role}Email"];
                var password = configuration[$"TestUsers:{role}Password"];

                // Validate configuration
                if (string.IsNullOrWhiteSpace(email) ||
                    string.IsNullOrWhiteSpace(password) ||
                    password == "REPLACE_WITH_NEW_PASSWORD")
                {
                    throw new InvalidOperationException(
                        $"Missing test user configuration for {role}.");
                }

                // Retrieve the existing test user
                var user = context.Users
                    .SingleOrDefault(u => u.Email == email);

                // Validate the user and role
                if (user == null || user.Role != role)
                {
                    throw new InvalidOperationException(
                        $"Invalid test user for role {role}.");
                }

                // Verify the existing password hash
                PasswordVerificationResult result;

                try
                {
                    result = passwordHasher.VerifyHashedPassword(
                        user, user.PasswordHash, password);
                }
                catch (FormatException)
                {
                    result = PasswordVerificationResult.Failed;
                }

                // Update the hash only when necessary
                if (result != PasswordVerificationResult.Success)
                {
                    user.PasswordHash =
                        passwordHasher.HashPassword(user, password);
                }
            }

            // Save both password hashes to the database
            context.SaveChanges();
        }
    }
}