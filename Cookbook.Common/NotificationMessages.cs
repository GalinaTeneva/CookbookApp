using System.Reflection.Metadata.Ecma335;

namespace Cookbook.Common
{
    public static class NotificationMessages
    {
        public const string UserNotFound = "The user you are trying to modify no longer exists.";

        public const string UserAlreadyInRole = "The user already has this role.";

        public const string RoleAssignedSuccessfully = "User role assigned successfully.";

        public const string UnexpectedError = "An unexpected error occurred. Please try again later.";

        public const string RoleNotFound = "The role you are trying to modify no longer exists.";

        public const string RoleRemovedSuccessfully = "User role removed successfully!";

        public const string UserDeletedSuccessfully = "User deleted successfully!";
    }
}
