using DomainContracts.Models;
using LlmClient;
using LlmClient.Models;
using System.Text.Json;

namespace Scanner
{
    public class ContradictionScanner
    {
        private OpenAIClient _openAIClient;
        private string _modelAI = ConfigLoader.GetSetting("scannerModel");
        private string _contradictionHintsTxt = @"D:\agency\srs-agent\src\SrsAgent\Scanner\Hints\contradictionHints.txt";
        private string _contradictionPrompt = @"D:\agency\srs-agent\src\SrsAgent\Scanner\Prompts\contradictionScanner.prompt.txt";
        private string _scannerGuardRails = @"D:\agency\srs-agent\src\SrsAgent\Scanner\Prompts\system_guardrails.prompt.txt";

        public ContradictionScanner()
        {
            _openAIClient = new OpenAIClient();
        }

        public async Task<List<Contradiction>> ScanAsync(string rawInput)
        {
            var ambiguiltyKeywords = HintLoader.LoadHints(_contradictionHintsTxt);

            // LLM intergrate
            var systemPrompt = File.ReadAllText(_scannerGuardRails);
            var userPrompt = File.ReadAllText(_contradictionPrompt)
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
            var scanResult = JsonSerializer.Deserialize<ContradictionScanResult>(result);
            var evidences = scanResult?.Contradiction ?? [];

            return evidences;
        }
    }
}
