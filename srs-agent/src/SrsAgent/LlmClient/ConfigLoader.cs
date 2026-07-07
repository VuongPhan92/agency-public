using Microsoft.Extensions.Configuration;

namespace LlmClient
{
    public static class ConfigLoader
    {
        private static IConfigurationRoot _config;

        static ConfigLoader()
        {
            var path = @"D:\agency\srs-agent\src\SrsAgent\LlmClient\";
            _config = new ConfigurationBuilder()
                .SetBasePath(path)
                .AddJsonFile("openAIConfig.json", optional: false, reloadOnChange: true)
                .Build();
        }

        public static string GetSetting(string key)
        {
            return _config[key]!;
        }
    }
}
