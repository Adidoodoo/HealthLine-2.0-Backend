namespace HealthLine.Models.Constants
{
    public static class AccountStatuses
    {
        public const string Active = "active";
        public const string Suspended = "suspended";
        public const string Deactivated = "deactivated";
    }

    public static class StaffStatuses
    {
        public const string Active = "active";
        public const string Inactive = "inactive";
    }

    public static class HospitalActivationStatuses
    {
        public const string Pending = "pending";
        public const string Active = "active";
        public const string Suspended = "suspended";
    }

    public static class QueueStatuses
    {
        public const string Waiting = "waiting";
        public const string Called = "called";
        public const string Serving = "serving";
        public const string Done = "done";
        public const string Skipped = "skipped";
        public const string Cancelled = "cancelled";

        public static readonly string[] Active = { Waiting, Called, Serving };
    }
}
