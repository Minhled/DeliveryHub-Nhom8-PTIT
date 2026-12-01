namespace ShipmentService.Models;
public class CreateShipmentRequest
{
    public string SenderName { get; set; } = "";
    public string SenderPhone { get; set; } = "";
    public string PickupAddress { get; set; } = "";
    public string RecipientName { get; set; } = "";
    public string RecipientPhone { get; set; } = "";
    public string DeliveryAddress { get; set; } = "";
    public decimal DistanceKm { get; set; }
    public decimal WeightKg { get; set; }
    public bool IsExpress { get; set; }
}