namespace ShipmentService.Models;
public class PricingQuoteResponse
{
    public string Currency { get; set; } = "VND";
    public decimal BaseFee { get; set; }
    public decimal DistanceFee { get; set; }
    public decimal WeightFee { get; set; }
    public decimal ExpressFee { get; set; }
    public decimal TotalFee { get; set; }
    public bool IsExpress { get; set; }
    public string Note { get; set; } = "";
}