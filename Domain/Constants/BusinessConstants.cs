namespace Domain.Constants;

public static class BusinessConstants
{
    public static readonly string[] Roles = { "Cliente", "Administrador", "Proveedor" };

    public static readonly Dictionary<string, string> DefaultPasswords = new()
    {
        { "Cliente", "Cliente123!" },
        { "Administrador", "Admin123!" },
        { "Proveedor", "Proveedor123!" }
    };
    public static class ReservationStatus
    {
        public const string Pending = "Pending";
        public const string Confirmed = "Confirmed";
        public const string Cancelled = "Cancelled";
        public const string Completed = "Completed";
    }

    public static class PaymentStatus
    {
        public const string Pending = "Pending";
        public const string Approved = "Approved";
        public const string Rejected = "Rejected";
        public const string Refunded = "Refunded";
    }

    public static class DepartureStatus
    {
        public const string Available = "Available";
        public const string Full = "Full";
        public const string Cancelled = "Cancelled";
        public const string InProgress = "InProgress";
        public const string Completed = "Completed";
    }

    public static class SupplierStatus
    {
        public const string Active = "Active";
        public const string Inactive = "Inactive";
        public const string Suspended = "Suspended";
        public const string PendingApproval = "PendingApproval";
    }
    public static class ContactPosition
    {
        public const string Manager = "Encargado";
        public const string Contact = "Contacto";
    }

    public static class ContactStatus
    {
        public const string Active = "Active";
        public const string Inactive = "Inactive";
    }
}