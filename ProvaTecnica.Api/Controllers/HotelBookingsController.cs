using Microsoft.AspNetCore.Mvc;
using ProvaTecnica.Application.DTOs.HotelBooking;
using ProvaTecnica.Application.Interfaces.HotelBooking;
using ProvaTecnica.Application.Validators;

namespace ProvaTecnica.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class HotelBookingsController : ControllerBase
{
    private readonly IHotelBookingService _service;

    public HotelBookingsController(IHotelBookingService service)
    {
        _service = service;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<HotelBookingResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(CancellationToken ct)
    {
        return Ok(await _service.GetAllAsync(ct));
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(HotelBookingResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id, CancellationToken ct)
    {
        return Ok(await _service.GetByIdAsync(id, ct));
    }

    [HttpPost]
    [ProducesResponseType(typeof(HotelBookingResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreateHotelBookingRequest request, CancellationToken ct)
    {
        var errors = HotelBookingValidator.Validate(request.HotelId, request.Name, request.Address, request.ClientId).ToList();
        if (errors.Count > 0) return BadRequest(new { errors });

        var created = await _service.CreateAsync(request, ct);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(HotelBookingResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateHotelBookingRequest request, CancellationToken ct)
    {
        var errors = HotelBookingValidator.Validate(request.HotelId, request.Name, request.Address, request.ClientId).ToList();
        if (errors.Count > 0) return BadRequest(new { errors });

        return Ok(await _service.UpdateAsync(id, request, ct));
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        await _service.DeleteAsync(id, ct);
        return NoContent();
    }
}