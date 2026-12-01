using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ShipmentService.Data;
using ShipmentService.Models;

namespace ShipmentService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ShipmentsController : ControllerBase
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly ShipmentDbContext _db;
    public ShipmentsController(IHttpClientFactory httpClientFactory, ShipmentDbContext db)
    { _httpClientFactory = httpClientFactory; _db = db; }

    [HttpGet("health")]
    public IActionResult Health() =>
        Ok(new { service = "ShipmentService", status = "Healthy", database = "PostgreSQL" });

    [HttpPost]
    public async Task<ActionResult<Shipment>> Create(
        [FromBody] CreateShipmentRequest request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.SenderName) ||
            string.IsNullOrWhiteSpace(request.SenderPhone) ||
            string.IsNullOrWhiteSpace(request.PickupAddress) ||
            string.IsNullOrWhiteSpace(request.RecipientName) ||
            string.IsNullOrWhiteSpace(request.RecipientPhone) ||
            string.IsNullOrWhiteSpace(request.DeliveryAddress))
            return BadRequest(new { message = "Vui lòng nhập đầy đủ thông tin người gửi, người nhận và địa chỉ." });

        if (request.DistanceKm <= 0 || request.WeightKg <= 0)
            return BadRequest(new { message = "Khoảng cách và cân nặng phải lớn hơn 0." });

        var pricingClient = _httpClientFactory.CreateClient("PricingService");
        PricingQuoteResponse? quote;
        try
        {
            var pricingResponse = await pricingClient.PostAsJsonAsync(
                "api/Pricing/quote",
                new { distanceKm = request.DistanceKm, weightKg = request.WeightKg, isExpress = request.IsExpress },
                cancellationToken);
            if (!pricingResponse.IsSuccessStatusCode)
                return StatusCode(StatusCodes.Status502BadGateway,
                    new { message = "PricingService không tính được phí giao hàng." });
            quote = await pricingResponse.Content.ReadFromJsonAsync<PricingQuoteResponse>(
                cancellationToken: cancellationToken);
        }
        catch (HttpRequestException)
        {
            return StatusCode(StatusCodes.Status502BadGateway,
                new { message = "Không kết nối được PricingService tại http://localhost:5001." });
        }

        if (quote is null)
            return StatusCode(StatusCodes.Status502BadGateway,
                new { message = "PricingService trả về dữ liệu không hợp lệ." });

        var shipment = new Shipment
        {
            TrackingCode = $"DH{DateTime.UtcNow:yyyyMMddHHmmss}{Random.Shared.Next(1000, 9999)}",
            SenderName = request.SenderName.Trim(),
            SenderPhone = request.SenderPhone.Trim(),
            PickupAddress = request.PickupAddress.Trim(),
            RecipientName = request.RecipientName.Trim(),
            RecipientPhone = request.RecipientPhone.Trim(),
            DeliveryAddress = request.DeliveryAddress.Trim(),
            DistanceKm = request.DistanceKm,
            WeightKg = request.WeightKg,
            IsExpress = request.IsExpress,
            ShippingFee = quote.TotalFee,
            Currency = quote.Currency,
            Status = "CREATED",
            CreatedAtUtc = DateTime.UtcNow
        };

        _db.Shipments.Add(shipment);
        await _db.SaveChangesAsync(cancellationToken);
        return CreatedAtAction(nameof(GetByTrackingCode),
            new { trackingCode = shipment.TrackingCode }, shipment);
    }

    [HttpGet("{trackingCode}")]
    public async Task<ActionResult<Shipment>> GetByTrackingCode(
        string trackingCode, CancellationToken cancellationToken)
    {
        var shipment = await _db.Shipments.AsNoTracking()
            .FirstOrDefaultAsync(x => x.TrackingCode == trackingCode, cancellationToken);
        return shipment is null ? NotFound(new { message = "Không tìm thấy vận đơn." }) : Ok(shipment);
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Shipment>>> GetAll(CancellationToken cancellationToken)
    {
        var shipments = await _db.Shipments.AsNoTracking()
            .OrderByDescending(x => x.CreatedAtUtc).ToListAsync(cancellationToken);
        return Ok(shipments);
    }
}