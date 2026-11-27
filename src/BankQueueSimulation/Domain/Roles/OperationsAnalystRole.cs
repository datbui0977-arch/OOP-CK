namespace BankQueueSimulation.Domain.Roles;

/// <summary>Chuyên viên phân tích vận hành: được làm mọi ca sử dụng và sửa tham số thô.</summary>
public sealed class OperationsAnalystRole : UserRole
{
    public override string Name => "Chuyên viên phân tích";

    public override bool CanEditRawParameters => true;

    public override bool CanPerform(UseCaseId useCase) => true;
}
