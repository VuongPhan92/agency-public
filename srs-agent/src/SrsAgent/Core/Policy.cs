using DomainContracts.Models;

namespace Core
{
    // có open question, contradiciton reqs chạy ra dc từ reconcile, cho qua hay chặn lại, policy gánh 
    public class Policy
    {
        public PolicyAuditResult Audit(List<ContradictionReq> contradictions, List<OpenQuestion> openQuestions)
        {

            if (contradictions.Any(c => c.Status == "Open"))
                return new PolicyAuditResult(IsBlocked: true, Reason: "Unresolved contradiction exists");

            if (openQuestions.Any(q => q.Status == "Open" && q.IsBlocking))
                return new PolicyAuditResult(IsBlocked: true, Reason: "Blocking open question exists");

            return new PolicyAuditResult(IsBlocked: false,Reason: "No blocking issues detected");// CAN GO NEXT STEP
        }
    }
}
