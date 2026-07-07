using DomainContracts;
using DomainContracts.Models;

namespace Core
{
    // So sánh kết quả cũ + mới => lưu vào file, => policy quyết
    public class Reconcile
    {
        private QuestionRegistry<OpenQuestion> _openQuestionRegistry;
        private QuestionRegistry<ContradictionReq> _contradictionRegistry;

        private string _openQuestionPath;
        private string _contradictionPath;

        public Reconcile(string openQuestionPath,string contradictionPath)
        {
            _openQuestionPath = openQuestionPath;
            _contradictionPath = contradictionPath; 
            _openQuestionRegistry = new QuestionRegistry<OpenQuestion>(_openQuestionPath);
            _contradictionRegistry = new QuestionRegistry<ContradictionReq>(_contradictionPath);
        }

        public List<OpenQuestion> OpenQuestionReconcile(List<OpenQuestionEvidence> evidences)
        {
            var existingQuestions = _openQuestionRegistry.Load();

            if (evidences.Count > 0)
            {
                var newEvidenceIds = evidences.Select(p => EvidenceHasher.Hash(p.Text, p.Reason));

                for (var i = 0; i < existingQuestions.Count; i++)
                {
                    // Question cũ chỉ resolve khi new evidences ko có đề cập
                    if (newEvidenceIds.All(p => !p.Equals(existingQuestions[i].Id)))
                    {
                        existingQuestions[i] = existingQuestions[i] with { Status = "Resolved" };
                    }
                }

                foreach (var e in evidences)
                {
                    var newQuestionId = EvidenceHasher.Hash(e.Text, e.Reason);

                    // Question mới add thêm khi không có id nào tồn tại trong list cũ
                    if (!existingQuestions.Any(p => p.Id.Equals(newQuestionId)))
                    {
                        existingQuestions.Add(new OpenQuestion
                        (
                            Id: newQuestionId,
                            Description: e.Text,
                            Type: e.Reason,
                            IsBlocking: !e.Reason.Contains("unspecified_ambiguity"),
                            Status: "Open"
                        ));
                    }
                }
            }
            return existingQuestions;
        }

        public List<ContradictionReq> ContradictionReconcile(List<Contradiction> contradictions)
        {
            var existingContras = _contradictionRegistry.Load();
            if (contradictions.Count > 0)
            {
                var newContraIds = contradictions.Select(p => EvidenceHasher.Hash($"{p.TextA}-{p.TextB}", p.Reason));

                for (var i = 0; i < existingContras.Count; i++)
                {
                    // Contra cũ chỉ resolve khi new contradictions ko có đề cập
                    if (newContraIds.All(p => !p.Equals(existingContras[i].Id)))
                    {
                        existingContras[i] = existingContras[i] with { Status = "Resolved" };
                    }
                }

                foreach (var e in contradictions)
                {
                    var newContraId = EvidenceHasher.Hash($"{e.TextA}-{e.TextB}", e.Reason);

                    // Question mới add thêm khi không có id nào tồn tại trong list cũ
                    if (!existingContras.Any(p => p.Id.Equals(newContraId)))
                    {
                        existingContras.Add(new ContradictionReq
                        (
                            Id: newContraId,
                            TextA: e.TextA,
                            TextB: e.TextB,
                            Description: e.Reason,
                            Status:"Open",
                            IsBlocking: true
                        ));

                    }
                }
            }
            return existingContras;
        }
    }
}
