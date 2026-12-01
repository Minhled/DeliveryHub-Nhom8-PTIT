namespace ShipmentService.Models;
public class Shipment
{
    public string TrackingCode { get; set; } = "";
    public string SenderName { get; set; } = "";
    public string SenderPhone { get; set; } = "";
    public string PickupAddress { get; set; } = "";
    public string RecipientName { get; set; } = "";
    public string RecipientPhone { get; set; } = "";
    public string DeliveryAddress { get; set; } = "";
    public decimal DistanceKm { get; set; }
    public decimal WeightKg { get; set; }
    public bool IsExpress { get; set; }
    public decimal ShippingFee { get; set; }
    public string Currency { get; set; } = "VND";
    public string Status { get; set; } = "CREATED";
    public DateTime CreatedAtUtc { get; set; }
}