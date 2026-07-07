using Core;
using DomainContracts.Models;
using LlmClient;
using LlmClient.Models;
using Scanner;
using System.Text;
using System.Text.Json;

namespace SrsAgent
{
    public class SrsAgent
    {
        private readonly Policy _decisionMaker;
        private readonly Reconcile _evidenceMaker;
        private readonly AmbiguityScanner _ambiguiltyScanner;
        private readonly ContradictionScanner _contradictionScanner;
        private readonly OpenAIClient _llmClient;
        private readonly QuestionRegistry<OpenQuestion> _openQuestionRegistry;
        private readonly QuestionRegistry<ContradictionReq> _contradictionRegistry;
        private string _openQuestionPath = @"D:\agency\srs-agent\output\open_questions.json";
        private string _contradictionPath = @"D:\agency\srs-agent\output\contradiction_requirements.json";
        private string _modelAI = "gpt-4.1";//ConfigLoader.GetSetting("model");

        public SrsAgent()
        {
            _decisionMaker = new Policy();
            _evidenceMaker = new Reconcile(openQuestionPath: _openQuestionPath,contradictionPath: _contradictionPath);
            _ambiguiltyScanner= new AmbiguityScanner();
            _contradictionScanner= new ContradictionScanner();
            _llmClient = new OpenAIClient();
            _openQuestionRegistry = new QuestionRegistry<OpenQuestion>(_openQuestionPath);
            _contradictionRegistry = new QuestionRegistry<ContradictionReq>(_contradictionPath);
        }
        public async Task Run()
        {
           



            var raw = File.ReadAllText(@"D:\agency\srs-agent\input\raw_requirements.md");

            // Scan raw input để tìm yêu cầu ko rõ ràng (ambiguilyu), yêu cầu vô lí (contradictions)
            var ambiguityEvidences = await _ambiguiltyScanner.ScanAsync(raw);
            var contradictionEvidences = await _contradictionScanner.ScanAsync(raw);

            // Ktra evidences với list đang có, update status accordingly
            var openQuestions = _evidenceMaker.OpenQuestionReconcile(ambiguityEvidences);

            var contradictions = new List<ContradictionReq>();//_evidenceMaker.ContradictionReconcile(contradictionEvidences);

            // persist state
            _openQuestionRegistry.Save(openQuestions);
            _contradictionRegistry.Save(contradictions);

            // Policy check xem cho qua để gen srs hay ko
            // Raw input đủ thông tin, ko conflict 
            var policyResult = _decisionMaker.Audit(contradictions, openQuestions);

            if (policyResult.IsBlocked)
            {
                Console.WriteLine($"SRS generation blocked: {policyResult.Reason}");
                return;
            }

            var canonicalTemplate = File.ReadAllText(@"D:\agency\srs-agent\templates\canonical_srs.md");

            // LLM intergrate
            string systemPrompt = File.ReadAllText(@"D:\agency\srs-agent\src\SrsAgent\SrsAgent\prompts\system_guardrails.prompt.txt");
            string userPrompt = File.ReadAllText(@"D:\agency\srs-agent\src\SrsAgent\SrsAgent\prompts\srs_fill.prompt.txt")
                .Replace("{{RAW_INPUT}}", raw)
                .Replace("{{TEMPLATE}}", canonicalTemplate);

            var key = Environment.GetEnvironmentVariable("SrsAgent");

            var payload = new OpenAIPayload
            {
                Model = _modelAI,
                Messages = new List<PayloadMessage>
                {
                    new()
                    {
                        Role = Role.system.ToString(),
                        Content = systemPrompt
                    },
                    new()
                    {
                        Role = Role.user.ToString(),
                        Content = userPrompt
                    }
                }
            };

            var srs = await _llmClient.PostPayloadAsync(payload);
            File.WriteAllText(@"D:\agency\srs-agent\output\srs_v1.md", srs);
            // If breaks canonical srs format: stop/ return error
            //if (!srs.Contains("## 1. Purpose") ||
            //    !srs.Contains("## 8. Open Questions"))
            //{
            //    Console.WriteLine("LLM violated canonical template");
            //}
            //else
            //{
            //    File.WriteAllText(@"D:\agency\srs-agent\output\srs_v1.md", srs);

            //    Console.WriteLine("SRS generated safely.");
            //}
        }
    }
}
