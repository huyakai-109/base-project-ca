namespace Domain.Constants;

public static class PermissionConstants
{
    public static readonly string[] All =
    [
        AssignRoles.ManageAssignRoles,
        Users.ViewUsers,
        Users.CreateUser,
        Users.UpdateUser,
        Users.DeactivateUser,
        Users.ActivateUser,
        Users.UnlockUser,
        Users.ResetPassUser,
        Examples.ViewExamples,
        Examples.ManageExamples
    ];

    public struct AssignRoles
    {
        public const string ManageAssignRoles = "ManageAssignRoles";
    }

    public struct Users
    {
        public const string ViewUsers = "ViewUsers";
        public const string CreateUser = "CreateUser";
        public const string UpdateUser = "UpdateUser";
        public const string DeactivateUser = "DeactivateUser";
        public const string ActivateUser = "ActivateUser";
        public const string UnlockUser = "UnlockUser";
        public const string ResetPassUser = "ResetPassUser";
    }

    public struct Examples
    {
        public const string ViewExamples = "ViewExamples";
        public const string ManageExamples = "ManageExamples";
    }
}
