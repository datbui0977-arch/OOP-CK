namespace BankQueueSimulation.Domain.Roles;

/// <summary>
/// Quản lý phòng giao dịch (BR-08): chỉ chạy mô phỏng và định biên trên kịch bản có sẵn;
/// không sửa tham số thô, không chạy kiểm chứng Erlang C (UC-02) và khảo sát độ nhạy (UC-04).
/// </summary>
public sealed class BranchManagerRole : UserRole
{
    public override string Name => "Quản lý phòng giao dịch";

    public override bool CanEditRawParameters => false;

    public override bool CanPerform(UseCaseId useCase) =>
        useCase is not (UseCaseId.UC02ValidateAgainstErlangC or UseCaseId.UC04SensitivityAnalysis);
}
