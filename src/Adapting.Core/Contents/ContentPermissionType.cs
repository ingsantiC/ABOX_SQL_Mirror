namespace Adapting.Core.Contents
{
    public enum ContentPermissionType
    {
        View,
        Edit,
        Delete
    }

    public enum ContentPermissionLevel
    {
        Inherit,
        None,
        Access,
        Modify,
        Total
    }

    public enum AccessCheckOperators
    {
        And,
        Or
    }
}
