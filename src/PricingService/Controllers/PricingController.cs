using Microsoft.AspNetCore.Mvc;
using PricingService.Models;

namespace PricingService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PricingController : ControllerBase
{
    // Bảng giá mẫu để kiểm thử; cần nhóm xác nhận trước khi chốt nghiệp vụ.
    private const decimal BaseFee = 15000m;
    private const decimal IncludedDistanceKm = 2m;
    private const decimal ExtraKmFee = 4000m;
    private const decimal IncludedWeightKg = 5m;
    private const decimal ExtraKgFee = 2000m;
    private const decimal ExpressSurchargeRate = 0.30m;

    [HttpGet("health")]
    public IActionResult Health() =>
        Ok(new { service = "PricingService", status = "Healthy" });

    [HttpPost("quote")]
    [ProducesResponseType(typeof(PricingResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public ActionResult<PricingResponse> Quote([FromBody] PricingRequest request)
    {
        if (request.DistanceKm <= 0 || request.DistanceKm > 5000)
            return BadRequest(new { message = "DistanceKm phải lớn hơn 0 và không vượt quá 5000 km." });

        if (request.WeightKg <= 0 || request.WeightKg > 1000)
            return BadRequest(new { message = "WeightKg phải lớn hơn 0 và không vượt quá 1000 kg." });

        var distanceFee = Math.Ceiling(Math.Max(0m, request.DistanceKm - IncludedDistanceKm)) * ExtraKmFee;
        var weightFee = Math.Ceiling(Math.Max(0m, request.WeightKg - IncludedWeightKg)) * ExtraKgFee;
        var subtotal = BaseFee + distanceFee + weightFee;
        var expressFee = request.IsExpress ? Math.Ceiling(subtotal * ExpressSurchargeRate) : 0m;

        return Ok(new PricingResponse
        {
            Currency = "VND",
            BaseFee = BaseFee,
            DistanceFee = distanceFee,
            WeightFee = weightFee,
            ExpressFee = expressFee,
            TotalFee = subtotal + expressFee,
            IsExpress = request.IsExpress,
            Note = "Đây là bảng giá mẫu phục vụ kiểm thử đồ án, chưa phải bảng giá chính thức."
        });
    }
}