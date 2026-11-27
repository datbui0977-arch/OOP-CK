using BankQueueSimulation.Domain.Exceptions;

namespace BankQueueSimulation.Domain.Roles;

/// <summary>
/// Vai trò người dùng. Lớp con quyết định được làm gì (ghi đè <see cref="CanPerform"/>);
/// việc từ chối viết một lần ở <see cref="EnsureCanPerform"/> của lớp cha nên mọi vai trò cư xử nhất quán.
/// </summary>
public abstract class UserRole
{
    public abstract string Name { get; }

    /// <summary>Được sửa trực tiếp tham số toán học thô λ, μ, c, T hay không.</summary>
    public abstract bool CanEditRawParameters { get; }

    public abstract bool CanPerform(UseCaseId useCase);

    /// <summary>BR-08: ném UnauthorizedRoleActionException nếu vai trò không được phép.</summary>
    public void EnsureCanPerform(UseCaseId useCase)
    {
        if (!CanPerform(useCase))
        {
            throw new UnauthorizedRoleActionException(Name, useCase.ToString());
        }
    }

    /// <summary>BR-08: chỉ vai trò được phép mới sửa tham số thô.</summary>
    public void EnsureCanEditRawParameters()
    {
        if (!CanEditRawParameters)
        {
            throw new UnauthorizedRoleActionException(Name, "sửa trực tiếp tham số λ, μ, c, T");
        }
    }

    public override string ToString() => Name;
}
