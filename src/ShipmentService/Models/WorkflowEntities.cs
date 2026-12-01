namespace ShipmentService.Models;

public class Driver
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string FullName { get; set; } = "";
    public string Phone { get; set; } = "";
    public string Status { get; set; } = "AVAILABLE";
    public string? VehiclePlate { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}

public class Assignment
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string TrackingCode { get; set; } = "";
    public Guid DriverId { get; set; }
    public string Type { get; set; } = "DELIVERY";
    public string Status { get; set; } = "PENDING_ACCEPT";
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime? RespondedAtUtc { get; set; }
}

public class TrackingEvent
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string TrackingCode { get; set; } = "";
    public string EventType { get; set; } = "";
    public string Description { get; set; } = "";
    public string? LocationText { get; set; }
    public DateTime OccurredAtUtc { get; set; } = DateTime.UtcNow;
}

public class DeliveryProof
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string TrackingCode { get; set; } = "";
    public string ReceiverName { get; set; } = "";
    public string Method { get; set; } = "OTP";
    public string? Note { get; set; }
    public DateTime SubmittedAtUtc { get; set; } = DateTime.UtcNow;
}

public class Incident
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string TrackingCode { get; set; } = "";
    public string Type { get; set; } = "";
    public string Description { get; set; } = "";
    public string Status { get; set; } = "OPEN";
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}

public class NotificationLog
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string TrackingCode { get; set; } = "";
    public string Channel { get; set; } = "IN_APP";
    public string Recipient { get; set; } = "";
    public string Message { get; set; } = "";
    public string Status { get; set; } = "QUEUED";
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}