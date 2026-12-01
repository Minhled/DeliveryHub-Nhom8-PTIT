using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ShipmentService.Data;
using ShipmentService.Models;

namespace ShipmentService.Controllers;

[ApiController]
[Route("api/workflow")]
public class WorkflowController : ControllerBase
{
    private readonly ShipmentDbContext _db;
    public WorkflowController(ShipmentDbContext db) => _db = db;

    [HttpGet("drivers")]
    public async Task<IActionResult> Drivers(CancellationToken ct) =>
        Ok(await _db.Drivers.AsNoTracking().OrderBy(x => x.FullName).ToListAsync(ct));

    [HttpPost("drivers")]
    public async Task<IActionResult> AddDriver(AddDriverRequest request, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(request.FullName) || string.IsNullOrWhiteSpace(request.Phone))
            return BadRequest(new { message = "Họ tên và số điện thoại tài xế là bắt buộc." });
        var driver = new Driver { FullName = request.FullName.Trim(), Phone = request.Phone.Trim(),
            VehiclePlate = request.VehiclePlate?.Trim(), Status = "AVAILABLE" };
        _db.Drivers.Add(driver);
        await _db.SaveChangesAsync(ct);
        return Created($"/api/workflow/drivers/{driver.Id}", driver);
    }

    [HttpPost("shipments/{trackingCode}/assign")]
    public async Task<IActionResult> Assign(string trackingCode, AssignDriverRequest request, CancellationToken ct)
    {
        var shipment = await _db.Shipments.FirstOrDefaultAsync(x => x.TrackingCode == trackingCode, ct);
        if (shipment is null) return NotFound(new { message = "Không tìm thấy vận đơn." });
        if (shipment.Status is "CANCELLED" or "DELIVERED" or "RETURNED")
            return Conflict(new { message = $"Không thể phân công đơn ở trạng thái {shipment.Status}." });

        var driver = await _db.Drivers.FirstOrDefaultAsync(x => x.Id == request.DriverId, ct);
        if (driver is null) return NotFound(new { message = "Không tìm thấy tài xế." });
        if (driver.Status != "AVAILABLE") return Conflict(new { message = "Tài xế hiện không sẵn sàng." });

        var assignment = new Assignment { TrackingCode = trackingCode, DriverId = driver.Id,
            Type = shipment.Status == "RETURNING" ? "RETURN" : "DELIVERY" };
        _db.Assignments.Add(assignment);
        driver.Status = "BUSY";
        await _db.SaveChangesAsync(ct);
        return Created($"/api/workflow/assignments/{assignment.Id}", assignment);
    }

    [HttpPost("assignments/{id:guid}/respond")]
    public async Task<IActionResult> Respond(Guid id, AssignmentResponseRequest request, CancellationToken ct)
    {
        var assignment = await _db.Assignments.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (assignment is null) return NotFound();
        if (assignment.Status != "PENDING_ACCEPT") return Conflict(new { message = "Phân công đã được xử lý." });
        var driver = await _db.Drivers.FirstOrDefaultAsync(x => x.Id == assignment.DriverId, ct);
        assignment.RespondedAtUtc = DateTime.UtcNow;
        if (request.Accept)
        {
            assignment.Status = "ACCEPTED";
            if (driver is not null) driver.Status = "ON_DELIVERY";
            var shipment = await _db.Shipments.FirstOrDefaultAsync(x => x.TrackingCode == assignment.TrackingCode, ct);
            if (shipment is not null && shipment.Status == "CONFIRMED") shipment.Status = "ASSIGNED";
            await AddEvent(assignment.TrackingCode, "DRIVER_ASSIGNED", "Tài xế đã nhận phân công.", null, ct);
        }
        else
        {
            assignment.Status = "REJECTED";
            if (driver is not null) driver.Status = "AVAILABLE";
            await AddEvent(assignment.TrackingCode, "ASSIGNMENT_REJECTED", "Tài xế từ chối phân công.", null, ct);
        }
        await _db.SaveChangesAsync(ct);
        return Ok(assignment);
    }

    [HttpPost("shipments/{trackingCode}/confirm")]
    public async Task<IActionResult> Confirm(string trackingCode, CancellationToken ct)
    {
        var shipment = await _db.Shipments.FirstOrDefaultAsync(x => x.TrackingCode == trackingCode, ct);
        if (shipment is null) return NotFound();
        if (shipment.Status != "CREATED") return Conflict(new { message = "Chỉ vận đơn CREATED mới được xác nhận." });
        shipment.Status = "CONFIRMED";
        await AddEvent(trackingCode, "SHIPMENT_CONFIRMED", "Khách gửi đã xác nhận vận đơn.", null, ct);
        await AddNotification(trackingCode, shipment.SenderPhone, "Vận đơn đã được xác nhận.", ct);
        await _db.SaveChangesAsync(ct);
        return Ok(shipment);
    }

    [HttpPost("shipments/{trackingCode}/events")]
    public async Task<IActionResult> AddTrackingEvent(string trackingCode, AddTrackingEventRequest request, CancellationToken ct)
    {
        var shipment = await _db.Shipments.FirstOrDefaultAsync(x => x.TrackingCode == trackingCode, ct);
        if (shipment is null) return NotFound();
        var allowed = new[] { "PICKED_UP", "IN_TRANSIT", "OUT_FOR_DELIVERY", "DELIVERY_FAILED", "RETURNING", "RETURNED" };
        if (!allowed.Contains(request.EventType)) return BadRequest(new { message = "EventType không hợp lệ." });

        shipment.Status = request.EventType switch
        {
            "PICKED_UP" => "PICKED_UP",
            "IN_TRANSIT" => "IN_TRANSIT",
            "OUT_FOR_DELIVERY" => "OUT_FOR_DELIVERY",
            "DELIVERY_FAILED" => "RETURNING",
            "RETURNING" => "RETURNING",
            "RETURNED" => "RETURNED",
            _ => shipment.Status
        };
        await AddEvent(trackingCode, request.EventType, request.Description, request.LocationText, ct);
        if (request.EventType == "DELIVERY_FAILED")
            _db.Incidents.Add(new Incident { TrackingCode = trackingCode, Type = "TU_CHOI_NHAN",
                Description = string.IsNullOrWhiteSpace(request.Description) ? "Giao hàng không thành công." : request.Description });
        await _db.SaveChangesAsync(ct);
        return Ok(new { trackingCode, status = shipment.Status });
    }

    [HttpGet("shipments/{trackingCode}/tracking")]
    public async Task<IActionResult> Tracking(string trackingCode, CancellationToken ct)
    {
        var exists = await _db.Shipments.AnyAsync(x => x.TrackingCode == trackingCode, ct);
        if (!exists) return NotFound(new { message = "Không tìm thấy vận đơn." });
        var events = await _db.TrackingEvents.AsNoTracking()
            .Where(x => x.TrackingCode == trackingCode)
            .OrderBy(x => x.OccurredAtUtc)
            .Select(x => new { x.EventType, x.Description, x.LocationText, x.OccurredAtUtc })
            .ToListAsync(ct);
        return Ok(events);
    }

    [HttpPost("shipments/{trackingCode}/proof")]
    public async Task<IActionResult> SubmitProof(string trackingCode, DeliveryProofRequest request, CancellationToken ct)
    {
        var shipment = await _db.Shipments.FirstOrDefaultAsync(x => x.TrackingCode == trackingCode, ct);
        if (shipment is null) return NotFound();
        if (shipment.Status is "CANCELLED" or "DELIVERED" or "RETURNED")
            return Conflict(new { message = "Trạng thái vận đơn không cho phép xác nhận giao hàng." });
        if (await _db.DeliveryProofs.AnyAsync(x => x.TrackingCode == trackingCode, ct))
            return Conflict(new { message = "Vận đơn đã có bằng chứng giao hàng." });
        if (string.IsNullOrWhiteSpace(request.ReceiverName))
            return BadRequest(new { message = "Tên người nhận là bắt buộc." });

        var proof = new DeliveryProof { TrackingCode = trackingCode, ReceiverName = request.ReceiverName.Trim(),
            Method = string.IsNullOrWhiteSpace(request.Method) ? "OTP" : request.Method.Trim().ToUpperInvariant(),
            Note = request.Note };
        _db.DeliveryProofs.Add(proof);
        shipment.Status = "DELIVERED";
        await AddEvent(trackingCode, "DELIVERED", "Đã xác nhận giao hàng thành công.", null, ct);
        await AddNotification(trackingCode, shipment.SenderPhone, "Vận đơn đã được giao thành công.", ct);
        var assignment = await _db.Assignments.Where(x => x.TrackingCode == trackingCode && x.Status == "ACCEPTED")
            .OrderByDescending(x => x.CreatedAtUtc).FirstOrDefaultAsync(ct);
        if (assignment is not null)
        {
            var driver = await _db.Drivers.FirstOrDefaultAsync(x => x.Id == assignment.DriverId, ct);
            if (driver is not null) driver.Status = "AVAILABLE";
        }
        await _db.SaveChangesAsync(ct);
        return Created($"/api/workflow/shipments/{trackingCode}/proof", proof);
    }

    [HttpGet("shipments/{trackingCode}/proof")]
    public async Task<IActionResult> GetProof(string trackingCode, CancellationToken ct)
    {
        var proof = await _db.DeliveryProofs.AsNoTracking().FirstOrDefaultAsync(x => x.TrackingCode == trackingCode, ct);
        return proof is null ? NotFound() : Ok(proof);
    }

    [HttpGet("shipments/{trackingCode}/incidents")]
    public async Task<IActionResult> Incidents(string trackingCode, CancellationToken ct) =>
        Ok(await _db.Incidents.AsNoTracking().Where(x => x.TrackingCode == trackingCode)
            .OrderByDescending(x => x.CreatedAtUtc).ToListAsync(ct));

    [HttpGet("notifications")]
    public async Task<IActionResult> Notifications(CancellationToken ct) =>
        Ok(await _db.NotificationLogs.AsNoTracking().OrderByDescending(x => x.CreatedAtUtc).Take(100).ToListAsync(ct));

    [HttpGet("assignments")]
    public async Task<IActionResult> Assignments(CancellationToken ct) =>
        Ok(await _db.Assignments.AsNoTracking().OrderByDescending(x => x.CreatedAtUtc).ToListAsync(ct));

    private async Task AddEvent(string code, string type, string description, string? location, CancellationToken ct)
    {
        _db.TrackingEvents.Add(new TrackingEvent { TrackingCode = code, EventType = type,
            Description = description, LocationText = location });
        await Task.CompletedTask;
    }

    private async Task AddNotification(string code, string recipient, string message, CancellationToken ct)
    {
        _db.NotificationLogs.Add(new NotificationLog { TrackingCode = code, Recipient = recipient, Message = message });
        await Task.CompletedTask;
    }
}

public record AddDriverRequest(string FullName, string Phone, string? VehiclePlate);
public record AssignDriverRequest(Guid DriverId);
public record AssignmentResponseRequest(bool Accept);
public record AddTrackingEventRequest(string EventType, string Description, string? LocationText);
public record DeliveryProofRequest(string ReceiverName, string? Method, string? Note);