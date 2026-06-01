using System.Text.Json;
using System.Text.Json.Serialization;

namespace AutomationRegression
{
    public class Credentials
    {
        [JsonPropertyName("email")]
        public string Email { get; set; } = string.Empty;

        [JsonPropertyName("password")]
        public string Password { get; set; } = string.Empty;

        [JsonPropertyName("headless")]
        public bool Headless { get; set; } = false;

        [JsonPropertyName("targetEnvironment")]
        public string TargetEnvironment { get; set; } = string.Empty;

        [JsonPropertyName("environments")]
        public Dictionary<string, string> Environments { get; set; } = new();

        public string AppUrl
        {
            get
            {
                if (Environments.TryGetValue(TargetEnvironment, out var url))
                    return url;

                throw new InvalidOperationException(
                    $"No URL configured for environment '{TargetEnvironment}'. " +
                    $"Valid environments: {string.Join(", ", Environments.Keys)}");
            }
        }

        public static Credentials LoadFromFile(string filePath)
        {
            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException($"Credentials file not found at: {filePath}");
            }

            string json = File.ReadAllText(filePath);
            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

            var credentials = JsonSerializer.Deserialize<Credentials>(json, options);

            if (credentials == null)
            {
                throw new InvalidOperationException("Failed to deserialize credentials file");
            }

            return credentials;
        }

        public static Credentials LoadFromProject(string relativePath = "POM\\credentials.json")
        {
            string projectRoot = GetProjectRootDirectory();
            string fullPath = Path.Combine(projectRoot, relativePath);
            return LoadFromFile(fullPath);
        }

        private static string GetProjectRootDirectory()
        {
            string currentDirectory = Directory.GetCurrentDirectory();
            DirectoryInfo directory = new DirectoryInfo(currentDirectory);

            while (directory != null && !directory.GetFiles("*.csproj").Any())
            {
                directory = directory.Parent;
            }

            if (directory == null)
            {
                throw new DirectoryNotFoundException("Could not find project root directory");
            }

            return directory.FullName;
        }
    }
}
