namespace BankQueueSimulation.Domain.Exceptions;

/// <summary>BR-08: vai trò hiện tại không được phép thực hiện chức năng này.</summary>
public sealed class UnauthorizedRoleActionException : BankQueueException
{
    public UnauthorizedRoleActionException(string roleName, string action)
        : base($"Vai trò \"{roleName}\" không được phép: {action}")
    {
        RoleName = roleName;
        Action = action;
    }

    public string RoleName { get; }

    public string Action { get; }
}
