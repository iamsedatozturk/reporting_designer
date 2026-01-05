namespace Erp.ReportDesigner.Permissions;

public static class ReportDesignerPermissions
{
    public const string GroupName = "ReportDesigner";

    public static class Reports
    {
        public const string Default = GroupName + ".Reports";
        public const string Create = Default + ".Create";
        public const string Edit = Default + ".Edit";
        public const string Delete = Default + ".Delete";
    }
}
