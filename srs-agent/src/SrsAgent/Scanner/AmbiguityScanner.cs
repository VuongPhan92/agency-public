using Core;
using DomainContracts;
using DomainContracts.Models;
using LlmClient;
using LlmClient.Models;
using System.Text.Json;

namespace Scanner
{
    public class AmbiguityScanner
    {
        private OpenAIClient _openAIClient;
        private string _modelAI = ConfigLoader.GetSetting("scannerModel");
        private string _ambiguiltyHintsTxt = @"D:\agency\srs-agent\src\SrsAgent\Scanner\Hints\ambiguiltyHints.txt";
        private string _ambiguiltyPrompt = @"D:\agency\srs-agent\src\SrsAgent\Scanner\Prompts\ambiguiltyScanner.prompt.txt";
        private string _scannerGuardRails = @"D:\agency\srs-agent\src\SrsAgent\Scanner\Prompts\system_guardrails.prompt.txt";

        public AmbiguityScanner()
        {
            _openAIClient = new OpenAIClient();
          
        }

        public async Task<List<OpenQuestionEvidence>> ScanAsync(string rawInput)
        {

            var ambiguiltyKeywords = HintLoader.LoadHints(_ambiguiltyHintsTxt);

            // LLM intergrate
            var systemPrompt = File.ReadAllText(_scannerGuardRails);
            var userPrompt = File.ReadAllText(_ambiguiltyPrompt)
                .Replace("{{RAW_REQUIREMENT_TEXT}}", rawInput)
                .Replace("{{HINT_KEYWORDS}}", ambiguiltyKeywords);

            var payload = new OpenAIPayload
            {
                Model = _modelAI,
                Messages = [
                    new() { Role=Role.system.ToString() ,Content = systemPrompt},
                    new() { Role =Role.user.ToString(),Content= userPrompt},
                ]
            };

            var result = await _openAIClient.PostPayloadAsync(payload);
            var scanResult = JsonSerializer.Deserialize<AmbiguityScanResult>(result);
            var evidences = scanResult?.Evidence ?? [];

            return evidences;
        }
    }
}
