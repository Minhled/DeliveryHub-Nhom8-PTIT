namespace PricingService.Models;

public class PricingRequest
{
    public decimal DistanceKm { get; set; }
    public decimal WeightKg { get; set; }
    public bool IsExpress { get; set; }
}